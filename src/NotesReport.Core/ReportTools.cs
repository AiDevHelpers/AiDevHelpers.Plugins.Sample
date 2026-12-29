using System.ComponentModel;
using System.Globalization;
using AiDevHelpers.Plugins;
using ModelContextProtocol.Server;
using Notes.Contracts;
using NotesReport.Common;

namespace NotesReport.Core;

[McpServerToolType]
public sealed class ReportTools(INotesContract notes, IContractApprovals approvals)
{
    [McpServerTool(Name = "notes_report")]
    [Description("Counts the saved notes and lists them.")]
    [SafeTool]
    public string Report()
    {
        var all = notes.List();
        return ReportText.Of(string.Format(CultureInfo.CurrentCulture, Strings.Get("Count"), all.Count), all);
    }

    [McpServerTool(Name = "notes_report_clear")]
    [Description("Deletes every note in the report.")]
    [DangerousTool(DangerLevel.High)]
    public async Task<string> ClearAsync(CancellationToken cancellationToken)
    {
        var all = notes.List();
        var ticket = await approvals.RequestAsync(typeof(INotesContract), nameof(INotesContract.Delete), Strings.Get("ClearReason"), [all], cancellationToken).ConfigureAwait(false);
        return string.Format(CultureInfo.CurrentCulture, Strings.Get("Cleared"), notes.Delete(all, ticket));
    }
}
