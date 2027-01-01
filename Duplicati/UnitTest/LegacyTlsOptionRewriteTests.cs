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

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Duplicati.Library.AutoUpdater;
using Duplicati.Library.Encryption;
using Duplicati.Library.SQLiteHelper;
using Duplicati.Library.Utility.Options;
using Duplicati.Server.Database;
using Microsoft.Data.Sqlite;
using NUnit.Framework;

namespace Duplicati.UnitTest;

/// <summary>
/// Tests that a destination stored before TLS became what a connection uses keeps connecting
/// the way it did: one without encryption gets <c>--disable-tls</c>, and one that asked for
/// TLS loses the spelling it no longer needs (issue #5205).
/// </summary>
[TestFixture]
[Category("ServerDatabase")]
public class LegacyTlsOptionRewriteTests
{
    private static bool HasDisableTls(string scheme)
        => scheme is "webdav" or "s3" or "tahoe" or "imap";

    private static Dictionary<string, string?> Options(string? useSsl, string? disableTls)
    {
        var options = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        if (useSsl != null)
            options["use-ssl"] = useSsl;
        if (disableTls != null)
            options["disable-tls"] = disableTls;
        return options;
    }

    // Asked for TLS: the old spelling goes, nothing is added
    [TestCase("webdav://host/path?use-ssl=true", "webdav://host/path")]
    [TestCase("webdav://host/path?auth-username=u&use-ssl=true&auth-password=p%26q", "webdav://host/path?auth-username=u&auth-password=p%26q")]
    [TestCase("webdav://host/path?use-ssl", "webdav://host/path")]
    [TestCase("webdav://host/path?USE-SSL=True", "webdav://host/path")]
    [TestCase("webdavs://host/path", "webdav://host/path")]
    [TestCase("webdavs://host/path?use-ssl=false", "webdav://host/path")]
    [TestCase("s3s://bucket/prefix?s3-server-name=host", "s3://bucket/prefix?s3-server-name=host")]
    // Did not ask for TLS: it is said now
    [TestCase("webdav://host/path", "webdav://host/path?disable-tls=true")]
    [TestCase("webdav://host/path?use-ssl=false", "webdav://host/path?disable-tls=true")]
    [TestCase("webdav://host/path?auth-username=u", "webdav://host/path?auth-username=u&disable-tls=true")]
    [TestCase("webdav://host/path?disable-tls=false", "webdav://host/path?disable-tls=true")]
    [TestCase("tahoe://host:3456/uri/URI:DIR2:abc", "tahoe://host:3456/uri/URI:DIR2:abc?disable-tls=true")]
    [TestCase("s3://bucket/prefix?s3-server-name=host%3A9000", "s3://bucket/prefix?s3-server-name=host%3A9000&disable-tls=true")]
    // Turning TLS off already won
    [TestCase("webdav://host/path?use-ssl=true&disable-tls=true", "webdav://host/path?disable-tls=true")]
    [TestCase("webdavs://host/path?disable-tls=true", "webdav://host/path?disable-tls=true")]
    public void AStoredUrlKeepsItsConnection(string url, string expected)
    {
        var rewrite = SslOptionsHelper.RewriteLegacyTlsUrl(url, Options(null, null), HasDisableTls);

        Assert.That(rewrite?.Url, Is.EqualTo(expected));
        Assert.That(rewrite!.RemoveUseSslOption, Is.False);
    }

    [TestCase("webdav://host/path?disable-tls=true")]
    [TestCase("s3://bucket/prefix?s3-server-name=https%3A%2F%2Fhost")]
    [TestCase("s3://bucket/prefix?s3-server-name=http%3A%2F%2Fhost")]
    [TestCase("file:///backups/a")]
    [TestCase("ftp://host/path")]
    [TestCase("ftps://host/path")]
    [TestCase("ssh://host/path?use-ssl=true")]
    [TestCase("not a url")]
    public void AUrlThatNeedsNothingIsLeftAlone(string url)
    {
        Assert.That(SslOptionsHelper.RewriteLegacyTlsUrl(url, Options(null, null), HasDisableTls), Is.Null);
    }

    [TestCase("webdav://host/path", "true", null, "webdav://host/path")]
    [TestCase("webdav://host/path", "", null, "webdav://host/path")]
    [TestCase("webdav://host/path", "false", null, "webdav://host/path?disable-tls=true")]
    [TestCase("webdav://host/path", "true", "true", "webdav://host/path")]
    // The url wins over the options next to it, as it does when the backup runs
    [TestCase("webdav://host/path?use-ssl=false", "true", null, "webdav://host/path?disable-tls=true")]
    [TestCase("webdav://host/path?use-ssl=true", "false", null, "webdav://host/path")]
    public void TheOptionsNextToTheUrlAreReadToo(string url, string? useSsl, string? disableTls, string expected)
    {
        var rewrite = SslOptionsHelper.RewriteLegacyTlsUrl(url, Options(useSsl, disableTls), HasDisableTls);

        Assert.That(rewrite?.Url, Is.EqualTo(expected));
        Assert.That(rewrite!.RemoveUseSslOption, Is.True);
    }

    [Test]
    public void AnS3EndpointInTheOptionsStillDecides()
    {
        var options = new Dictionary<string, string?> { ["s3-server-name"] = "http://host:9000" };

        Assert.That(SslOptionsHelper.RewriteLegacyTlsUrl("s3://bucket/prefix", options, HasDisableTls), Is.Null);
    }

    [Test]
    public void RewritingTwiceChangesNothingMore()
    {
        foreach (var url in new[] { "webdav://host/path", "webdav://host/path?use-ssl=true", "webdavs://host/path", "s3://bucket/p?use-ssl=false&s3-server-name=host" })
        {
            var first = SslOptionsHelper.RewriteLegacyTlsUrl(url, Options(null, null), HasDisableTls)!.Url;
            var second = SslOptionsHelper.RewriteLegacyTlsUrl(first, Options(null, null), HasDisableTls);

            // A url without either option is the one case that cannot be told from a new one,
            // which is why the server runs the rewrite once
            if (first.Contains("disable-tls=true"))
                Assert.That(second, Is.Null, url);
        }
    }

    private string _tempDataFolder = null!;
    private SqliteConnection _db = null!;
    private Connection _connection = null!;

    [SetUp]
    public async Task SetUpAsync()
    {
        _tempDataFolder = Path.Combine(Path.GetTempPath(), $"duplicati-legacy-tls-test-{Guid.NewGuid()}");
        Directory.CreateDirectory(_tempDataFolder);

        var path = Path.Combine(_tempDataFolder, DataFolderManager.SERVER_DATABASE_FILENAME);
        _db = await SQLiteLoader.LoadConnectionAsync(path);
        DatabaseUpgrader.UpgradeDatabase(_db, path, typeof(Library.RestAPI.Database.DatabaseSchemaMarker));
        _connection = new Connection(_db, true, null, _tempDataFolder, () => { });
    }

    [TearDown]
    public void TearDown()
    {
        _connection?.Dispose();
        try { Directory.Delete(_tempDataFolder, true); }
        catch { /* Best effort cleanup */ }
    }

    private List<string> ReadColumn(string sql)
    {
        var result = new List<string>();
        using var cmd = _db.CreateCommand();
        cmd.CommandText = sql;
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
            result.Add(rd.GetString(0));
        return result;
    }

    [Test]
    public void TheStoredBackupsAreRewrittenOnce()
    {
        using (var cmd = _db.CreateCommand())
        {
            cmd.CommandText = @"
                INSERT INTO ""Backup"" (""ID"", ""Name"", ""Tags"", ""TargetURL"", ""DBPath"") VALUES
                    (1, 'tls in url', '', 'webdav://host/a?use-ssl=true', 'a.sqlite'),
                    (2, 'plain', '', 'webdav://host/b?auth-username=u', 'b.sqlite'),
                    (3, 'tls in option', '', 's3://bucket/c?s3-server-name=host', 'c.sqlite'),
                    (4, 'other', '', 'file:///backups/d', 'd.sqlite'),
                    (5, 'suffix', '', 'webdavs://host/e', 'e.sqlite');
                INSERT INTO ""Option"" (""BackupID"", ""Filter"", ""Name"", ""Value"") VALUES
                    (3, '', '--use-ssl', 'true'), (3, '', '--s3-client', 'aws'),
                    (4, '', '--use-ssl', 'true'),
                    (-1, '', '--use-ssl', 'false');";
            cmd.ExecuteNonQuery();
        }

        Assert.That(_connection.ApplicationSettings.HasRewrittenTlsOptions, Is.False);
        _connection.RewriteLegacyTlsOptions(HasDisableTls);

        Assert.That(ReadColumn(@"SELECT ""TargetURL"" FROM ""Backup"" ORDER BY ""ID"""), Is.EqualTo(new[]
        {
            "webdav://host/a",
            "webdav://host/b?auth-username=u&disable-tls=true",
            "s3://bucket/c?s3-server-name=host",
            "file:///backups/d",
            "webdav://host/e"
        }));
        Assert.That(ReadColumn(@"SELECT ""BackupID"" || ':' || ""Name"" FROM ""Option"" WHERE ""Name"" LIKE '--%' ORDER BY ""BackupID"", ""Name"""),
            Is.EqualTo(new[] { "-1:--use-ssl", "3:--s3-client", "4:--use-ssl" }),
            "Only the option of a destination that was rewritten is removed");
        Assert.That(_connection.ApplicationSettings.HasRewrittenTlsOptions, Is.True);
    }

    private void Execute(string sql)
    {
        using var cmd = _db.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    [Test]
    public void TheOptionsOfAllBackupsAreRead()
    {
        Execute(@"
            INSERT INTO ""Backup"" (""ID"", ""Name"", ""Tags"", ""TargetURL"", ""DBPath"") VALUES
                (1, 'follows', '', 'webdav://host/a', 'a.sqlite'),
                (2, 'own option', '', 'webdav://host/b', 'b.sqlite');
            INSERT INTO ""Option"" (""BackupID"", ""Filter"", ""Name"", ""Value"") VALUES
                (-1, '', '--use-ssl', 'true'),
                (2, '', '--use-ssl', 'false');");

        _connection.RewriteLegacyTlsOptions(HasDisableTls);

        Assert.That(ReadColumn(@"SELECT ""TargetURL"" FROM ""Backup"" ORDER BY ""ID"""),
            Is.EqualTo(new[] { "webdav://host/a", "webdav://host/b?disable-tls=true" }));
        Assert.That(ReadColumn(@"SELECT ""BackupID"" || ':' || ""Value"" FROM ""Option"" WHERE ""Name"" = '--use-ssl'"),
            Is.EqualTo(new[] { "-1:true" }), "The option for all backups is not one the rewrite can take away");
    }

    [Test]
    public void TheOtherStoredUrlsAreRewrittenToo()
    {
        Execute(@"
            INSERT INTO ""Backup"" (""ID"", ""Name"", ""Tags"", ""TargetURL"", ""DBPath"") VALUES
                (1, 'tls', '', 'webdav://host/a', 'a.sqlite');
            INSERT INTO ""Option"" (""BackupID"", ""Filter"", ""Name"", ""Value"") VALUES
                (1, '', '--use-ssl', 'true');
            INSERT INTO ""BackupTargetUrl"" (""ID"", ""BackupID"", ""TargetUrlKey"", ""TargetURL"", ""Options"") VALUES
                (1, 1, 'follows', 's3://bucket/x?s3-server-name=host', NULL),
                (2, 1, 'own option', 'webdav://other/y', '{""use-ssl"":""false"",""mode"":""inline""}'),
                (3, 1, 'in url', 'webdavs://other/z', NULL);
            INSERT INTO ""Source"" (""BackupID"", ""Path"") VALUES
                (1, '@/mnt/mail|imap://mail.example.com/INBOX?auth-username=u&use-ssl=false'),
                (1, '@/mnt/files|webdav://files.example.com/docs'),
                (1, '/home/user/');
            INSERT INTO ""ConnectionString"" (""ID"", ""Name"", ""BaseUrl"", ""CreatedAt"", ""UpdatedAt"") VALUES
                (1, 'tls', 'webdav://host?auth-username=u&use-ssl=true', 0, 0),
                (2, 'plain', 's3://bucket?s3-server-name=host', 0, 0),
                (3, 'other', 'ssh://host/folder', 0, 0);");

        _connection.RewriteLegacyTlsOptions(HasDisableTls);

        Assert.That(ReadColumn(@"SELECT ""TargetURL"" FROM ""Backup"""), Is.EqualTo(new[] { "webdav://host/a" }));
        Assert.That(ReadColumn(@"SELECT ""TargetURL"" FROM ""BackupTargetUrl"" ORDER BY ""ID"""), Is.EqualTo(new[]
        {
            "s3://bucket/x?s3-server-name=host",
            "webdav://other/y?disable-tls=true",
            "webdav://other/z"
        }));
        Assert.That(ReadColumn(@"SELECT ""Path"" FROM ""Source"" ORDER BY ""rowid"""), Is.EqualTo(new[]
        {
            "@/mnt/mail|imap://mail.example.com/INBOX?auth-username=u&disable-tls=true",
            "@/mnt/files|webdav://files.example.com/docs",
            "/home/user/"
        }));
        Assert.That(ReadColumn(@"SELECT ""BaseUrl"" FROM ""ConnectionString"" ORDER BY ""ID"""), Is.EqualTo(new[]
        {
            "webdav://host?auth-username=u",
            "s3://bucket?s3-server-name=host&disable-tls=true",
            "ssh://host/folder"
        }));
        Assert.That(ReadColumn(@"SELECT ""Name"" FROM ""Option"" WHERE ""BackupID"" = 1"), Is.Empty);
    }

    [TestCase("true", "webdav://host/a")]
    [TestCase("false", "webdav://host/a?disable-tls=true")]
    public void AnOptionThatAnotherUrlStillReadsIsKept(string useSsl, string expected)
    {
        // FTP reads the option as another name for its own, and has no option that turns TLS off
        Execute($@"
            INSERT INTO ""Backup"" (""ID"", ""Name"", ""Tags"", ""TargetURL"", ""DBPath"") VALUES
                (1, 'mixed', '', 'webdav://host/a', 'a.sqlite');
            INSERT INTO ""Option"" (""BackupID"", ""Filter"", ""Name"", ""Value"") VALUES
                (1, '', '--use-ssl', '{useSsl}');
            INSERT INTO ""Source"" (""BackupID"", ""Path"") VALUES
                (1, '@/mnt/ftp|ftp://host/dir');");

        _connection.RewriteLegacyTlsOptions(HasDisableTls);

        Assert.That(ReadColumn(@"SELECT ""TargetURL"" FROM ""Backup"""), Is.EqualTo(new[] { expected }));
        Assert.That(ReadColumn(@"SELECT ""Path"" FROM ""Source"""), Is.EqualTo(new[] { "@/mnt/ftp|ftp://host/dir" }));
        Assert.That(ReadColumn(@"SELECT ""Value"" FROM ""Option"" WHERE ""Name"" = '--use-ssl'"), Is.EqualTo(new[] { useSsl }));
    }

    [Test]
    public async Task EncryptedFieldsAreReadAndStoredEncrypted()
    {
        var folder = Path.Combine(_tempDataFolder, "encrypted");
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, DataFolderManager.SERVER_DATABASE_FILENAME);
        var key = EncryptedFieldHelper.KeyInstance.CreateKey("a good and long password");

        using var db = await SQLiteLoader.LoadConnectionAsync(path);
        DatabaseUpgrader.UpgradeDatabase(db, path, typeof(Library.RestAPI.Database.DatabaseSchemaMarker));
        using var connection = new Connection(db, false, key, folder, () => { });

        List<string> Read(string sql)
        {
            var result = new List<string>();
            using var cmd = db.CreateCommand();
            cmd.CommandText = sql;
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
                result.Add(rd.GetString(0));
            return result;
        }

        using (var cmd = db.CreateCommand())
        {
            cmd.CommandText = @"
                INSERT INTO ""Backup"" (""ID"", ""Name"", ""Tags"", ""TargetURL"", ""DBPath"") VALUES (1, 'plain', '', @Url, 'a.sqlite');
                INSERT INTO ""BackupTargetUrl"" (""ID"", ""BackupID"", ""TargetUrlKey"", ""TargetURL"", ""Options"") VALUES (1, 1, 'second', @Target, @Options);
                INSERT INTO ""Source"" (""BackupID"", ""Path"") VALUES (1, @Source);
                INSERT INTO ""ConnectionString"" (""ID"", ""Name"", ""BaseUrl"", ""CreatedAt"", ""UpdatedAt"") VALUES (1, 'c', @Base, 0, 0);";
            cmd.Parameters.AddWithValue("@Url", EncryptedFieldHelper.Encrypt("webdav://host/a?auth-password=p", key));
            cmd.Parameters.AddWithValue("@Target", EncryptedFieldHelper.Encrypt("webdav://other/b", key));
            // Each value of the options is stored as its encrypted JSON text
            var encryptedTrue = EncryptedFieldHelper.Encrypt("\"true\"", key);
            cmd.Parameters.AddWithValue("@Options", "{\"use-ssl\":\"" + encryptedTrue + "\"}");
            cmd.Parameters.AddWithValue("@Source", EncryptedFieldHelper.Encrypt("@/mnt/mail|imap://mail.example.com/INBOX", key));
            cmd.Parameters.AddWithValue("@Base", EncryptedFieldHelper.Encrypt("webdavs://host", key));
            cmd.ExecuteNonQuery();
        }

        connection.RewriteLegacyTlsOptions(HasDisableTls);

        string Single(string sql)
        {
            var stored = Read(sql);
            Assert.That(stored, Has.Count.EqualTo(1));
            Assert.That(EncryptedFieldHelper.IsEncryptedString(stored[0]), Is.True, sql);
            return EncryptedFieldHelper.Decrypt(stored[0], key);
        }

        Assert.That(Single(@"SELECT ""TargetURL"" FROM ""Backup"""), Is.EqualTo("webdav://host/a?auth-password=p&disable-tls=true"));
        Assert.That(Single(@"SELECT ""TargetURL"" FROM ""BackupTargetUrl"""), Is.EqualTo("webdav://other/b"), "The encrypted option of the destination asks for TLS");
        Assert.That(Single(@"SELECT ""Path"" FROM ""Source"""), Is.EqualTo("@/mnt/mail|imap://mail.example.com/INBOX?disable-tls=true"));
        Assert.That(Single(@"SELECT ""BaseUrl"" FROM ""ConnectionString"""), Is.EqualTo("webdav://host"));
        Assert.That(connection.ApplicationSettings.HasRewrittenTlsOptions, Is.True);
    }

    [Test]
    public void TheRegisteredDestinationsAreFound()
    {
        using (var cmd = _db.CreateCommand())
        {
            cmd.CommandText = @"
                INSERT INTO ""Backup"" (""ID"", ""Name"", ""Tags"", ""TargetURL"", ""DBPath"") VALUES
                    (1, 'webdav', '', 'webdav://host/a', 'a.sqlite'),
                    (2, 's3', '', 's3://bucket/b?use-ssl=true', 'b.sqlite'),
                    (3, 'ftp', '', 'ftp://host/c', 'c.sqlite');
                INSERT INTO ""Source"" (""BackupID"", ""Path"") VALUES
                    (1, '@/mnt/mail|imap://mail.example.com/INBOX');";
            cmd.ExecuteNonQuery();
        }

        _connection.RewriteLegacyTlsOptions();

        Assert.That(ReadColumn(@"SELECT ""TargetURL"" FROM ""Backup"" ORDER BY ""ID"""),
            Is.EqualTo(new[] { "webdav://host/a?disable-tls=true", "s3://bucket/b", "ftp://host/c" }));
        Assert.That(ReadColumn(@"SELECT ""Path"" FROM ""Source"""),
            Is.EqualTo(new[] { "@/mnt/mail|imap://mail.example.com/INBOX?disable-tls=true" }), "A source provider is found as well");
    }
}
