namespace KeyEventLogger;

/// <summary>
/// Tek bir klavye olayının kaydı (zaman, olay türü, tuş, yardımcı tuşlar).
/// </summary>
public class KeyLogEntry
{
    public DateTime Time { get; }
    public string EventType { get; }
    public Keys Key { get; }
    public Keys Modifiers { get; }

    public KeyLogEntry(DateTime time, string eventType, Keys key, Keys modifiers)
    {
        Time = time;
        EventType = eventType;
        Key = key;
        Modifiers = modifiers;
    }

    /// <summary>Tuşun okunabilir adı (D1 yerine 1, Oemcomma yerine , gibi).</summary>
    public string KeyName => Key switch
    {
        >= Keys.D0 and <= Keys.D9 => ((int)(Key - Keys.D0)).ToString(),
        >= Keys.NumPad0 and <= Keys.NumPad9 => "Num" + (int)(Key - Keys.NumPad0),
        Keys.Return => "Enter",
        Keys.Space => "Space",
        Keys.Back => "Backspace",
        Keys.Oemcomma => ",",
        Keys.OemPeriod => ".",
        Keys.OemMinus => "-",
        Keys.Oemplus => "+",
        Keys.ShiftKey => "Shift",
        Keys.ControlKey => "Ctrl",
        Keys.Menu => "Alt",
        _ => Key.ToString()
    };

    public override string ToString()
    {
        string mods = Modifiers == Keys.None ? "" : $"  [{Modifiers.ToString().Replace(", ", "+")}]";
        return $"{Time:yyyy-MM-dd HH:mm:ss.fff}  {EventType,-7}  {KeyName}{mods}";
    }
}
