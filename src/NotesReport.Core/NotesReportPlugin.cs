using AiDevHelpers.Plugins;

namespace NotesReport.Core;

/// <summary>The entry point. Info, the tool list and plugin.xml come from the attributes.</summary>
[McpPlugin("aidevhelpers.notesreport", "NotesReport", "Reports on the notes.")]
[RequiresContract("aidevhelpers.notes", "1.0", MaxLevel = DangerLevel.High)]
public sealed partial class NotesReportPlugin
{
    public void Setup(IPluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.AddToolType(typeof(ReportTools));
    }
}
