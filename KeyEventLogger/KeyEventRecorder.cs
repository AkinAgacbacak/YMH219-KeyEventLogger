namespace KeyEventLogger;

/// <summary>
/// Kayıt durumunu ve kayıt listesini yönetir. Form'dan bağımsızdır;
/// sadece kendisine verilen olayları saklar (global hook YOKTUR).
/// </summary>
public class KeyEventRecorder
{
    private readonly List<KeyLogEntry> _entries = new();

    public bool IsRecording { get; private set; }
    public IReadOnlyList<KeyLogEntry> Entries => _entries;

    public event EventHandler? RecordingStateChanged;

    public void Start()
    {
        if (IsRecording) return;
        IsRecording = true;
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Stop()
    {
        if (!IsRecording) return;
        IsRecording = false;
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Clear() => _entries.Clear();

    /// <summary>Kayıt açıksa olayı listeye ekler ve kaydı döndürür; kapalıysa null.</summary>
    public KeyLogEntry? Record(string eventType, Keys key, Keys modifiers)
    {
        if (!IsRecording) return null;
        var entry = new KeyLogEntry(DateTime.Now, eventType, key, modifiers);
        _entries.Add(entry);
        return entry;
    }

    // ---------------- İstatistik ve filtre ----------------

    /// <summary>Basılan tuş sayısı (sadece KeyDown olayları sayılır).</summary>
    public int TotalKeyPresses => _entries.Count(e => e.EventType == "KeyDown");

    public IEnumerable<(string Key, int Count)> TopKeys(int count) =>
        _entries.Where(e => e.EventType == "KeyDown")
                .GroupBy(e => e.KeyName)
                .Select(g => (g.Key, g.Count()))
                .OrderByDescending(x => x.Item2)
                .Take(count);

    public IEnumerable<KeyLogEntry> Filter(DateTime from, DateTime to) =>
        _entries.Where(e => e.Time >= from && e.Time <= to);

    // ---------------- Dosya işlemleri ----------------

    public static void SaveToFile(string path, IEnumerable<KeyLogEntry> entries)
    {
        using var writer = new StreamWriter(path, append: false, System.Text.Encoding.UTF8);
        writer.WriteLine("# Key Event Logger kaydı - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        writer.WriteLine("# Zaman                    Olay     Tuş");
        foreach (var entry in entries)
        {
            writer.WriteLine(entry.ToString());
        }
    }
}
