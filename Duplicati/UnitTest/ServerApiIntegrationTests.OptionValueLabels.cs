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

using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Duplicati.UnitTest;

public partial class ServerApiIntegrationTests
{
    /// <summary>
    /// The system information gives a client the labels of the values of --cpu-intensity,
    /// and leaves the field out for an option without labels (#5421)
    /// </summary>
    [Test]
    [Category("Integration")]
    public async Task TheSystemInfoGivesTheLabelsOfTheCpuIntensity_Async()
    {
        await WithAuthenticatedServerAsync(async httpClient =>
        {
            var systemInfo = await httpClient.GetFromJsonAsync<JsonElement>("/api/v1/systeminfo", JsonOptions).ConfigureAwait(false);

            var options = AllOptions(systemInfo).ToList();
            var option = options.First(x => x.GetProperty("Name").GetString() == "cpu-intensity");

            var labels = option.GetProperty("ValueLabels").EnumerateArray().ToList();
            Assert.That(labels.Select(x => x.GetProperty("Value").GetString()), Is.EqualTo(new[] { "1", "5", "10" }));
            Assert.That(labels.Select(x => x.GetProperty("Label").GetString()), Is.All.Not.Empty);

            // An option without labels looks the way it did before the field existed
            var unlabelled = options.First(x => x.GetProperty("Name").GetString() == "backup-test-percentage");
            Assert.That(unlabelled.TryGetProperty("ValueLabels", out _), Is.False);

            // The values themselves are what they were
            Assert.That(
                option.GetProperty("ValidValues").EnumerateArray().Select(x => x.GetString()),
                Is.EqualTo(Enumerable.Range(1, 10).Select(x => x.ToString())));
        }).ConfigureAwait(false);
    }
}
