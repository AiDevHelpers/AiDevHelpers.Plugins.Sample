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

    public int Delete(IReadOnlyList<string> texts)
    {
        lock (gate)
        {
            var notes = All();
            var kept = notes.Where(n => !texts.Contains(n)).ToList();
            if (kept.Count < notes.Count)
            {
                File.WriteAllLines(path, kept);
            }

            return notes.Count - kept.Count;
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
