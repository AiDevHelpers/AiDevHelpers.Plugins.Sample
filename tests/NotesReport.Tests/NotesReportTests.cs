using System.Reflection;
using AiDevHelpers.Plugins;
using AiDevHelpers.Plugins.Testing;
using ModelContextProtocol.Protocol;
using Notes.Contracts;
using NotesReport.Core;

namespace NotesReport.Tests;

public sealed class NotesReportTests
{
    private static string Metadata(string key) => typeof(NotesReportTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>().Single(a => a.Key == key).Value!;

    private static string Project(string name) => Path.Combine(Metadata("RepoRoot"), "src", name);

    private static string Manifest => Path.Combine(Project("NotesReport.Core"), "obj", Metadata("Configuration"), "net10.0", "plugin", "NotesReport", "plugin.xml");

    private static string Text(CallToolResult result) => string.Concat(result.Content.OfType<TextContentBlock>().Select(c => c.Text));

    private static Task<PluginTestHost> Start(FakeContracts contracts) =>
        PluginTestHost.StartWithContractsAsync(new NotesReportPlugin(), Manifest, contracts, null, CancellationToken.None);

    [Fact]
    public async Task TheReportCountsAndListsTheNotes()
    {
        await using var host = await Start(new FakeContracts().Provide<INotesContract>(new FakeNotes("a", "b")));

        var report = Text(await host.CallToolAsync("notes_report"));

        Assert.Contains("2", report);
        Assert.Contains("a", report);
        Assert.Contains("b", report);
    }

    [Fact]
    public async Task ClearingAsksOnceWithEveryNoteAndDeletesThem()
    {
        var notes = new FakeNotes("a", "b");
        var contracts = new FakeContracts().Provide<INotesContract>(notes);
        await using var host = await Start(contracts);

        await host.CallToolAsync("notes_report_clear");

        var asked = Assert.Single(contracts.Requests);
        Assert.Equal(nameof(INotesContract.Delete), asked.Method);
        Assert.Equal(["a", "b"], Assert.IsAssignableFrom<IEnumerable<string>>(Assert.Single(asked.Arguments)));
        Assert.Empty(notes.List());
    }

    [Fact]
    public async Task ADeclinedClearDeletesNothing()
    {
        var notes = new FakeNotes("a");
        await using var host = await Start(new FakeContracts { Approve = false }.Provide<INotesContract>(notes));

        Assert.True((await host.CallToolAsync("notes_report_clear")).IsError);
        Assert.Single(notes.List());
    }

    private sealed class FakeNotes(params string[] initial) : INotesContract
    {
        private readonly List<string> notes = [.. initial];

        public IReadOnlyList<string> List() => [.. notes];

        public int Delete(IReadOnlyList<string> texts, ApprovalTicket ticket) => notes.RemoveAll(texts.Contains);
    }
}
