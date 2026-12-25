using System.Diagnostics;
using System.IO.Compression;
using System.Reflection;
using AiDevHelpers.Plugins;
using AiDevHelpers.Plugins.Loader;
using AiDevHelpers.Plugins.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using ModelContextProtocol.Protocol;
using Notes.Core;

namespace Notes.Tests;

public sealed class NotesPluginTests
{
    private static string Metadata(string key) => typeof(NotesPluginTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>().Single(a => a.Key == key).Value!;

    private static string Manifest => Path.Combine(Metadata("RepoRoot"), "src", "Notes.Core", "plugin.xml");

    private static string Text(CallToolResult result) => string.Concat(result.Content.OfType<TextContentBlock>().Select(c => c.Text));

    private static Dictionary<string, object?> Note(string text) => new() { ["text"] = text };

    [Fact]
    public async Task AnAddedNoteIsListed()
    {
        await using var host = await PluginTestHost.StartAsync(new NotesPlugin(), Manifest);

        await host.CallToolAsync("notes_add", Note("first"));

        Assert.Contains("first", Text(await host.CallToolAsync("notes_list")));
    }

    [Fact]
    public async Task ABlankNoteIsRefused()
    {
        await using var host = await PluginTestHost.StartAsync(new NotesPlugin(), Manifest);

        Assert.True((await host.CallToolAsync("notes_add", Note(" "))).IsError);
    }

    [Fact]
    public async Task AddingIsDeclaredDangerousAndListingIsNot()
    {
        await using var host = await PluginTestHost.StartAsync(new NotesPlugin(), Manifest);

        Assert.Equal(DangerLevel.Low, host.Tools.Single(t => t.Name == "notes_add").Level);
        Assert.Equal(DangerLevel.None, host.Tools.Single(t => t.Name == "notes_list").Level);
    }

    [Fact]
    public void ThePackagedZipLoadsInAHost()
    {
        var temp = Path.Combine(Path.GetTempPath(), "notes-" + Guid.NewGuid().ToString("N"));
        try
        {
            var run = new ProcessStartInfo("pwsh") { RedirectStandardOutput = true };
            foreach (var argument in new[]
            {
                "-NoProfile", "-File", Path.Combine(Metadata("RepoRoot"), "scripts", "pack-plugin.ps1"),
                "-PluginFolder", Path.GetDirectoryName(Manifest)!, "-BuildOutput", Metadata("PluginOutput"),
                "-Version", "1.0.0", "-OutputDir", temp, "-NoPause",
            })
            {
                run.ArgumentList.Add(argument);
            }

            using var process = Process.Start(run)!;
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            Assert.True(process.ExitCode == 0, output);

            var root = Path.Combine(temp, "plugins");
            ZipFile.ExtractToDirectory(Path.Combine(temp, "Notes-1.0.0.zip"), Path.Combine(root, "Notes"));
            using var report = PluginHost.LoadAll(
                [new PluginRoot(root, PluginSource.User)],
                safeMode: false,
                new AlwaysTrusted(),
                new AlwaysRequest(),
                new PluginLoadOptions(Path.Combine(temp, "data"), _ => new ConfigurationBuilder().Build(), NullLoggerFactory.Instance));

            Assert.Empty(report.Skipped);
            Assert.Equal("aidevhelpers.notes", Assert.Single(report.Loaded).Info.Id);
        }
        finally
        {
            if (Directory.Exists(temp))
            {
                Directory.Delete(temp, recursive: true);
            }
        }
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
