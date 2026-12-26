namespace NotesReport.Common;

/// <summary>The shape of a report.</summary>
public static class ReportText
{
    public static string Of(string header, IReadOnlyList<string> notes) => string.Join('\n', new[] { header }.Concat(notes));
}
