using AiDevHelpers.Plugins;
using Notes.Common;
using Notes.Contracts;

namespace Notes.Core;

/// <summary>The contract as this plugin provides it. The host has checked the ticket before a call arrives here.</summary>
public sealed class NotesContract(INoteStore store) : INotesContract
{
    public IReadOnlyList<string> List() => store.All();

    public int Delete(IReadOnlyList<string> texts, ApprovalTicket ticket) => store.Delete(texts);
}
