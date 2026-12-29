using System.IO.Compression;
using System.Reflection;
using AiDevHelpers.Plugins;
using AiDevHelpers.Plugins.Loader;
using Microsoft.Extensions.Logging.Abstractions;

namespace Packaging.Tests;

public sealed class PackagedPluginTests
{
    private static string Metadata(string key) => typeof(PackagedPluginTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>().Single(a => a.Key == key).Value!;

    [Fact]
    public void BothPackagedZipsLoadWithTheProviderFirst()
    {
        var temp = Path.Combine(Path.GetTempPath(), "notesreport-" + Guid.NewGuid().ToString("N"));
        try
        {
            var root = Path.Combine(temp, "plugins");
            Unpack(root, "Notes", "1.1.0");
            Unpack(root, "NotesReport", "1.0.0");
            Assert.False(File.Exists(Path.Combine(root, "NotesReport", "Notes.Contracts.dll")));

            using var report = PluginHost.LoadAll(
                [new PluginRoot(root, PluginSource.User)],
                safeMode: false,
                new AlwaysTrusted(),
                new AlwaysRequest(),
                new PluginLoadOptions(Path.Combine(temp, "data"), NullLoggerFactory.Instance));

            Assert.Empty(report.Skipped);
            Assert.Equal(["aidevhelpers.notes", "aidevhelpers.notesreport"], report.Loaded.Select(p => p.Info.Id));
        }
        finally
        {
            try
            {
                Directory.Delete(temp, recursive: true);
            }
            catch (UnauthorizedAccessException)
            {
                // A loaded assembly stays mapped until it is collected.
            }
        }
    }

    // Building a plugin project writes its zip to the artifacts folder.
    private static void Unpack(string root, string name, string version) =>
        ZipFile.ExtractToDirectory(Path.Combine(Metadata("RepoRoot"), "artifacts", $"{name}-{version}.zip"), Path.Combine(root, name));

    private sealed class AlwaysTrusted : IPluginTrustStore
    {
        public bool IsTrusted(DiscoveredPlugin plugin) => true;
    }

    private sealed class AlwaysRequest : IPluginPolicy
    {
        public ToolMode? ModeFor(string pluginId) => ToolMode.Request;
    }
}
