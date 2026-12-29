using System.ComponentModel;
using AiDevHelpers.Plugins;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using Notes.Common;

namespace Notes.Core;

/// <summary>The plugin's tools. Every tool says whether it is safe or dangerous.</summary>
[McpServerToolType]
public sealed class NoteTools(INoteStore store)
{
    [McpServerTool(Name = "notes_list")]
    [Description("Lists the saved notes, oldest first.")]
    [SafeTool]
    public string List() => string.Join('\n', store.All());

    [McpServerTool(Name = "notes_delete")]
    [Description("Deletes the notes that equal the text.")]
    [DangerousTool(DangerLevel.High)]
    public string Delete([Description("The note.")] string text) =>
        store.Delete([text]) > 0 ? Strings.Get("NoteDeleted") : throw new McpException(Strings.Get("NoSuchNote"));

    [McpServerTool(Name = "notes_add")]
    [Description("Saves a note.")]
    [DangerousTool(DangerLevel.Low)]
    public string Add([Description("The note.")] string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new McpException(Strings.Get("EmptyNote"));
        }

        store.Add(text);
        return Strings.Get("NoteSaved");
    }
}
