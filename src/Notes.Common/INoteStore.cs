namespace Notes.Common;

/// <summary>The notes a plugin keeps. In the Common assembly so another plugin could share the contract later.</summary>
public interface INoteStore
{
    IReadOnlyList<string> All();

    void Add(string text);

    int Delete(IReadOnlyList<string> texts);
}
