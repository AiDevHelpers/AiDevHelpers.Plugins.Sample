using Notes.Common;

namespace Notes.Core;

/// <summary>One note per line in the plugin's own data folder.</summary>
public sealed class FileNoteStore(string folder) : INoteStore
{
    private readonly Lock gate = new();
    private readonly string path = Path.Combine(folder, "notes.txt");

    public IReadOnlyList<string> All()
    {
        lock (gate)
        {
            return File.Exists(path) ? File.ReadAllLines(path) : [];
        }
    }

    public void Add(string text)
    {
        lock (gate)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.AppendAllLines(path, [text.ReplaceLineEndings(" ")]);
        }
    }
}
