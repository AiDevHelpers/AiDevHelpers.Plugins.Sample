using AiDevHelpers.Plugins;
using Notes.Common;

namespace Notes.Core;

/// <summary>The entry point. The host creates it, reads <see cref="Info"/> and calls <see cref="Setup"/> once.</summary>
public sealed class NotesPlugin : IMcpPlugin, IToolProvider
{
    public PluginInfo Info { get; } = new("aidevhelpers.notes", "Notes", new Version(1, 0, 0), "Keeps short notes.", PluginApiVersion.Current);

    public void Setup(IPluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var folder = Path.Combine(context.DataDirectory, "notes");
        context.AddSingleton<INoteStore>(_ => new FileNoteStore(folder));
        context.AddToolType(typeof(NoteTools));
    }

    // The category of a plugin's tool is its id: that is the name the person's policy entry uses.
    public IReadOnlyList<ToolDescriptor> GetTools() =>
    [
        new("notes_list", Info.Id, DangerLevel.None, ToolMode.Allow),
        new("notes_add", Info.Id, DangerLevel.Low, ToolMode.Request),
    ];
}
