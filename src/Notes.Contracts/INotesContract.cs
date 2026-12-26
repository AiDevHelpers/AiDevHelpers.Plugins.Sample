using AiDevHelpers.Plugins;

namespace Notes.Contracts;

/// <summary>What another plugin may do with the notes. Contract id <c>aidevhelpers.notes</c>, version 1.0.</summary>
public interface INotesContract
{
    /// <summary>The saved notes, oldest first.</summary>
    IReadOnlyList<string> List();

    /// <summary>Deletes every note that equals one of the texts and returns how many went. The person approves each call.</summary>
    [DangerousOperation(DangerLevel.High)]
    int Delete(IReadOnlyList<string> texts, ApprovalTicket ticket);
}
