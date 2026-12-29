using AiDevHelpers.Plugins;
using Notes.Common;
using Notes.Contracts;

namespace Notes.Core;

/// <summary>The entry point. Info, the tool list and plugin.xml come from the attributes.</summary>
[McpPlugin("aidevhelpers.notes", "Notes", "Keeps short notes.")]
[PluginData("notes", AiDevHelpers.Plugins.Manifest.DataEntryKind.State, AiDevHelpers.Plugins.Manifest.DataRebuild.CreateEmpty)]
[ProvidesContract("aidevhelpers.notes", "1.0", "Notes.Contracts.dll")]
public sealed partial class NotesPlugin
{
    public void Setup(IPluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var folder = Path.Combine(context.DataDirectory, "notes");
        context.AddSingleton<INoteStore>(_ => new FileNoteStore(folder));
        context.AddToolType(typeof(NoteTools));
        context.ProvideContract<INotesContract, NotesContract>();
    }
}
