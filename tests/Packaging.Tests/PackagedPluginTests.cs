using System.Diagnostics;
using System.IO.Compression;
using System.Reflection;
using AiDevHelpers.Plugins;
using AiDevHelpers.Plugins.Loader;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace Packaging.Tests;

public sealed class PackagedPluginTests
{
    private static string Metadata(string key) => typeof(PackagedPluginTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>().Single(a => a.Key == key).Value!;

    private static string Project(string name) => Path.Combine(Metadata("RepoRoot"), "src", name);

    [Fact]
    public void BothPackagedZipsLoadWithTheProviderFirst()
    {
        var temp = Path.Combine(Path.GetTempPath(), "notesreport-" + Guid.NewGuid().ToString("N"));
        try
        {
            var root = Path.Combine(temp, "plugins");
            Pack(temp, root, "Notes.Core", "Notes", "1.1.0");
            Pack(temp, root, "NotesReport.Core", "NotesReport", "1.0.0");
            Assert.False(File.Exists(Path.Combine(root, "NotesReport", "Notes.Contracts.dll")));

            using var report = PluginHost.LoadAll(
                [new PluginRoot(root, PluginSource.User)],
                safeMode: false,
                new AlwaysTrusted(),
                new AlwaysRequest(),
                new PluginLoadOptions(Path.Combine(temp, "data"), _ => new ConfigurationBuilder().Build(), NullLoggerFactory.Instance));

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

    private static void Pack(string temp, string root, string project, string name, string version)
    {
        var run = new ProcessStartInfo("pwsh") { RedirectStandardOutput = true };
        foreach (var argument in new[]
        {
            "-NoProfile", "-File", Path.Combine(Metadata("RepoRoot"), "scripts", "pack-plugin.ps1"),
            "-PluginFolder", Project(project),
            "-BuildOutput", Path.Combine(Project(project), "bin", Metadata("Configuration"), "net10.0"),
            "-Version", version, "-OutputDir", temp, "-NoPause",
        })
        {
            run.ArgumentList.Add(argument);
        }

        using var process = Process.Start(run)!;
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        Assert.True(process.ExitCode == 0, output);
        ZipFile.ExtractToDirectory(Path.Combine(temp, $"{name}-{version}.zip"), Path.Combine(root, name));
    }

    private sealed class AlwaysTrusted : IPluginTrustStore
    {
        public bool IsTrusted(DiscoveredPlugin plugin) => true;
    }

    private sealed class AlwaysRequest : IPluginPolicy
    {
        public ToolMode? ModeFor(string pluginId) => ToolMode.Request;
    }
}
