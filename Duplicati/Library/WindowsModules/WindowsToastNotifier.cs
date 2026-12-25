// Copyright (C) 2026, The Duplicati Team
// https://duplicati.com, hello@duplicati.com
//
// Permission is hereby granted, free of charge, to any person obtaining a
// copy of this software and associated documentation files (the "Software"),
// to deal in the Software without restriction, including without limitation
// the rights to use, copy, modify, merge, publish, distribute, sublicense,
// and/or sell copies of the Software, and to permit persons to whom the
// Software is furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in
// all copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS
// OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING
// FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER
// DEALINGS IN THE SOFTWARE.

using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Duplicati.Library.Interface;
using Microsoft.Win32;

namespace Duplicati.Library.WindowsModules;

/// <summary>
/// Shows notifications as Windows toast notifications.
/// The Windows Runtime is called through its COM interfaces, because the .NET projection
/// of the Windows Runtime is a 23 MB assembly.
/// An unpackaged desktop application must register an AppUserModelID, which gives the
/// toast its name and icon, and a COM class that Windows calls when a toast is clicked.
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class WindowsToastNotifier : INativeNotifier
{
    /// <summary>
    /// The registry key with the classes of the current user
    /// </summary>
    private const string ClassesKey = @"Software\Classes";

    /// <summary>
    /// The icon to show on the toasts, relative to the installation folder
    /// </summary>
    private static readonly string IconPath = Path.Combine("webroot", "ngax", "favicon", "android-icon-192x192.png");

    /// <summary>
    /// The path of the running program
    /// </summary>
    private static readonly string ProgramPath = Environment.ProcessPath
        ?? throw new PlatformNotSupportedException("The path of the running program is not known");

    /// <summary>
    /// The longest AppUserModelID that Windows accepts
    /// </summary>
    private const int MaxAppUserModelIdLength = 128;

    /// <summary>
    /// The path of the program with the separators that an AppUserModelID can have
    /// </summary>
    private static readonly string ProgramId = ProgramPath.Replace('\\', '/');

    /// <summary>
    /// The COM class that Windows calls when a toast is clicked. It is derived from the path of
    /// the program, so that two installations do not receive the clicks of each other.
    /// </summary>
    /// <remarks>
    /// This and <see cref="AppUserModelId"/> are the values that Microsoft.Toolkit.Uwp.Notifications
    /// used, so the notification settings that a user has made for Duplicati in Windows stay in effect.
    /// </remarks>
    public static Guid ActivatorClassId { get; }
        = new Guid(SHA1.HashData(Encoding.UTF8.GetBytes(ProgramId)).AsSpan(0, 16), bigEndian: true);

    /// <summary>
    /// The AppUserModelID the toasts are shown with
    /// </summary>
    public static string AppUserModelId { get; }
        = ProgramId.Length <= MaxAppUserModelIdLength ? ProgramId : ActivatorClassId.ToString("D");

    /// <inheritdoc/>
    public Action? NotificationClicked { get; set; }

    /// <summary>
    /// Creates a new toast notifier and hooks up activation handling.
    /// </summary>
    public WindowsToastNotifier()
    {
        // The COM class must be registered before the first toast is shown
        RegisterApplication();

        var classId = ActivatorClassId;
        CoRegisterClassObject(ref classId, new ActivatorFactory(this), CLSCTX_LOCAL_SERVER, REGCLS_MULTIPLEUSE, out _);
    }

    /// <inheritdoc/>
    public void Notify(NativeNotificationLevel level, string title, string message)
    {
        var xml = (IXmlDocumentIO)ActivateInstance("Windows.Data.Xml.Dom.XmlDocument");
        WithHString(CreateToastXml(title, message), xml.LoadXml);

        var toast = GetActivationFactory<IToastNotificationFactory>("Windows.UI.Notifications.ToastNotification")
            .CreateToastNotification((IXmlDocument)xml);

        IToastNotifier? notifier = null;
        var manager = GetActivationFactory<IToastNotificationManagerStatics>("Windows.UI.Notifications.ToastNotificationManager");
        WithHString(AppUserModelId, id => notifier = manager.CreateToastNotifierWithId(id));

        notifier!.Show(toast);
    }

    /// <summary>
    /// Creates the description of a toast
    /// </summary>
    /// <param name="title">The title of the toast</param>
    /// <param name="message">The message of the toast</param>
    /// <returns>The toast XML</returns>
    public static string CreateToastXml(string title, string message)
        => new XElement("toast",
            new XElement("visual",
                new XElement("binding",
                    new XAttribute("template", "ToastGeneric"),
                    new XElement("text", RemoveInvalidXmlCharacters(title)),
                    new XElement("text", RemoveInvalidXmlCharacters(message))
                )
            )
        ).ToString(SaveOptions.DisableFormatting);

    /// <summary>
    /// Removes the characters that XML does not allow, such as control characters and
    /// unpaired surrogates, as they can be part of a file name in a message
    /// </summary>
    /// <param name="value">The text to clean</param>
    /// <returns>The text without the characters</returns>
    private static string RemoveInvalidXmlCharacters(string? value)
        => string.Concat((value ?? string.Empty).EnumerateRunes()
            .Where(x => x != Rune.ReplacementChar && (!x.IsBmp || XmlConvert.IsXmlChar((char)x.Value)))
            .Select(x => x.ToString()));

    /// <summary>
    /// Registers the AppUserModelID and the COM class for the current user
    /// </summary>
    private static void RegisterApplication()
    {
        using (var key = Registry.CurrentUser.CreateSubKey($@"{ClassesKey}\CLSID\{ActivatorClassId:B}\LocalServer32"))
            key.SetValue(null, $"\"{ProgramPath}\" -ToastActivated");

        using (var key = Registry.CurrentUser.CreateSubKey($@"{ClassesKey}\AppUserModelId\{AppUserModelId}"))
        {
            key.SetValue("DisplayName", "Duplicati");
            key.SetValue("CustomActivator", ActivatorClassId.ToString("B"));

            var icon = Path.Combine(AppContext.BaseDirectory, IconPath);
            if (File.Exists(icon))
            {
                key.SetValue("IconUri", icon);
                key.SetValue("IconBackgroundColor", "FFDDDDDD");
            }
        }
    }

    /// <summary>
    /// Creates a Windows Runtime object
    /// </summary>
    /// <param name="className">The name of the Windows Runtime class</param>
    /// <returns>The new object</returns>
    private static object ActivateInstance(string className)
    {
        object? result = null;
        WithHString(className, name => RoActivateInstance(name, out result));
        return result!;
    }

    /// <summary>
    /// Gets the interface with the static methods or constructors of a Windows Runtime class
    /// </summary>
    /// <typeparam name="T">The interface to get</typeparam>
    /// <param name="className">The name of the Windows Runtime class</param>
    /// <returns>The interface</returns>
    private static T GetActivationFactory<T>(string className) where T : class
    {
        object? result = null;
        var interfaceId = typeof(T).GUID;
        WithHString(className, name => RoGetActivationFactory(name, ref interfaceId, out result));
        return (T)result!;
    }

    /// <summary>
    /// Calls a method with a string in the format of the Windows Runtime
    /// </summary>
    /// <param name="value">The string to pass</param>
    /// <param name="action">The method to call</param>
    private static void WithHString(string value, Action<IntPtr> action)
    {
        WindowsCreateString(value, value.Length, out var handle);
        try
        {
            action(handle);
        }
        finally
        {
            _ = WindowsDeleteString(handle);
        }
    }

    /// <summary>
    /// Creates the object that Windows calls when a toast is clicked
    /// </summary>
    /// <param name="owner">The notifier to report the click to</param>
    [ComVisible(true)]
    private sealed class ActivatorFactory(WindowsToastNotifier owner) : IClassFactory
    {
        /// <summary>The result code for a class that cannot be part of an aggregate</summary>
        private const int CLASS_E_NOAGGREGATION = unchecked((int)0x80040110);

        /// <inheritdoc/>
        public int CreateInstance(IntPtr outer, ref Guid interfaceId, out IntPtr result)
        {
            result = IntPtr.Zero;
            if (outer != IntPtr.Zero)
                return CLASS_E_NOAGGREGATION;

            var unknown = Marshal.GetIUnknownForObject(new Activator(owner));
            try
            {
                return Marshal.QueryInterface(unknown, in interfaceId, out result);
            }
            finally
            {
                Marshal.Release(unknown);
            }
        }

        /// <inheritdoc/>
        public int LockServer(bool doLock) => 0;
    }

    /// <summary>
    /// Receives the click on a toast
    /// </summary>
    /// <param name="owner">The notifier to report the click to</param>
    [ComVisible(true)]
    private sealed class Activator(WindowsToastNotifier owner) : INotificationActivationCallback
    {
        /// <inheritdoc/>
        public void Activate(string appUserModelId, string invokedArgs, IntPtr data, uint count)
            // Return to Windows at once, and keep the handler off the UI thread
            => Task.Run(() => owner.NotificationClicked?.Invoke());
    }

    private const uint CLSCTX_LOCAL_SERVER = 4;
    private const uint REGCLS_MULTIPLEUSE = 1;

    [DllImport("ole32.dll", PreserveSig = false)]
    private static extern void CoRegisterClassObject(ref Guid classId, [MarshalAs(UnmanagedType.Interface)] IClassFactory factory, uint context, uint flags, out uint cookie);

    [DllImport("combase.dll", PreserveSig = false)]
    private static extern void RoActivateInstance(IntPtr className, [MarshalAs(UnmanagedType.IUnknown)] out object instance);

    [DllImport("combase.dll", PreserveSig = false)]
    private static extern void RoGetActivationFactory(IntPtr className, ref Guid interfaceId, [MarshalAs(UnmanagedType.IUnknown)] out object factory);

    [DllImport("combase.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
    private static extern void WindowsCreateString(string value, int length, out IntPtr handle);

    [DllImport("combase.dll")]
    private static extern int WindowsDeleteString(IntPtr handle);

    // The Windows Runtime interfaces derive from IInspectable, which .NET no longer supports.
    // They are declared as IUnknown with the three IInspectable methods first. Methods that
    // follow the last one used here are left out.

    [ComImport, Guid("00000001-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IClassFactory
    {
        [PreserveSig]
        int CreateInstance(IntPtr outer, ref Guid interfaceId, out IntPtr result);
        [PreserveSig]
        int LockServer([MarshalAs(UnmanagedType.Bool)] bool doLock);
    }

    [ComImport, Guid("53E31837-6600-4A81-9395-75CFFE746F94"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface INotificationActivationCallback
    {
        void Activate([MarshalAs(UnmanagedType.LPWStr)] string appUserModelId, [MarshalAs(UnmanagedType.LPWStr)] string invokedArgs, IntPtr data, uint count);
    }

    [ComImport, Guid("F7F3A506-1E87-42D6-BCFB-B8C809FA5494"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IXmlDocument
    {
    }

    [ComImport, Guid("6CD0E74E-EE65-4489-9EBF-CA43E87BA637"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IXmlDocumentIO
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        void LoadXml(IntPtr xml);
    }

    [ComImport, Guid("04124B20-82C6-4229-B109-FD9ED4662B53"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IToastNotificationFactory
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        IToastNotification CreateToastNotification(IXmlDocument content);
    }

    [ComImport, Guid("997E2675-059E-4E60-8B06-1760917C8B80"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IToastNotification
    {
    }

    [ComImport, Guid("75927B93-03F3-41EC-91D3-6E5BAC1B38E7"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IToastNotifier
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        void Show(IToastNotification notification);
    }

    [ComImport, Guid("50AC103F-D235-4598-BBEF-98FE4D1A3AD4"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IToastNotificationManagerStatics
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        IToastNotifier CreateToastNotifier();
        IToastNotifier CreateToastNotifierWithId(IntPtr applicationId);
    }
}
