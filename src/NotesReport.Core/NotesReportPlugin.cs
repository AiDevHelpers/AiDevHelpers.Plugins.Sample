using AiDevHelpers.Plugins;

namespace NotesReport.Core;

/// <summary>A plugin that works only through another plugin's contract.</summary>
public sealed class NotesReportPlugin : IMcpPlugin, IToolProvider, AiDevHelpers.Plugins.Settings.ISettingsContributor
{
    public PluginInfo Info { get; } = new("aidevhelpers.notesreport", "NotesReport", new Version(1, 0, 0), "Reports on the notes.", PluginApiVersion.Current);

    public void Setup(IPluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.AddToolType(typeof(ReportTools));
    }

    public IReadOnlyList<AiDevHelpers.Plugins.Settings.PageDescriptor> GetPages() => [];

    public IReadOnlyList<ToolDescriptor> GetTools() =>
    [
        new("notes_report", Info.Id, DangerLevel.None, ToolMode.Allow),
        new("notes_report_clear", Info.Id, DangerLevel.High, ToolMode.Request),
    ];
}
