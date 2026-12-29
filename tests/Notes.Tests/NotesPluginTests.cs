using System.Reflection;
using AiDevHelpers.Plugins;
using AiDevHelpers.Plugins.Testing;
using ModelContextProtocol.Protocol;
using Notes.Core;

namespace Notes.Tests;

public sealed class NotesPluginTests
{
    private static string Metadata(string key) => typeof(NotesPluginTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>().Single(a => a.Key == key).Value!;

    private static string Manifest => Path.Combine(Metadata("RepoRoot"), "src", "Notes.Core", "obj", Metadata("Configuration"), "net10.0", "plugin", "Notes", "plugin.xml");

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
    public async Task ADeletedNoteIsNoLongerListed()
    {
        await using var host = await PluginTestHost.StartAsync(new NotesPlugin(), Manifest);
        await host.CallToolAsync("notes_add", Note("first"));
        await host.CallToolAsync("notes_add", Note("second"));

        await host.CallToolAsync("notes_delete", Note("first"));

        Assert.Equal("second", Text(await host.CallToolAsync("notes_list")));
        Assert.Equal(DangerLevel.High, host.Tools.Single(t => t.Name == "notes_delete").Level);
    }
}
