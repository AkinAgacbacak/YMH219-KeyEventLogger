namespace KeyEventLogger;

public partial class MainForm : Form
{
    private readonly KeyEventRecorder _recorder = new();

    public MainForm()
    {
        InitializeComponent();
        _recorder.RecordingStateChanged += (_, _) => UpdateRecordingIndicator();

        dtpFrom.Value = DateTime.Today;
        dtpTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
        UpdateRecordingIndicator();
        UpdateStatistics();
    }

    // ---------------- Klavye olayları (KeyPreview = true) ----------------
    // Olaylar yalnızca bu form aktifken gelir. Başka pencerelerdeki tuşlar yakalanmaz.

    private void MainForm_KeyDown(object? sender, KeyEventArgs e) => HandleKeyEvent("KeyDown", e);

    private void MainForm_KeyUp(object? sender, KeyEventArgs e)
    {
        if (chkKeyUp.Checked) HandleKeyEvent("KeyUp", e);
    }

    private void HandleKeyEvent(string eventType, KeyEventArgs e)
    {
        var entry = _recorder.Record(eventType, e.KeyCode, e.Modifiers);
        if (entry == null) return;

        lstLog.Items.Add(entry);
        lstLog.TopIndex = lstLog.Items.Count - 1; // son kayda kaydır
        lblLastKey.Text = "Son tuş: " + entry.KeyName;
        UpdateStatistics();
    }

    // ---------------- Butonlar ----------------

    private void BtnStart_Click(object? sender, EventArgs e)
    {
        _recorder.Start();
        FocusLog();
    }

    private void BtnStop_Click(object? sender, EventArgs e)
    {
        _recorder.Stop();
        FocusLog();
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        _recorder.Clear();
        lstLog.Items.Clear();
        lblLastKey.Text = "Son tuş: -";
        UpdateStatistics();
        FocusLog();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        var visible = lstLog.Items.Cast<KeyLogEntry>().ToList();
        if (visible.Count == 0)
        {
            MessageBox.Show("Kaydedilecek kayıt yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"keylog_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            KeyEventRecorder.SaveToFile(dialog.FileName, visible);
            MessageBox.Show($"{visible.Count} kayıt dosyaya yazıldı.", "Kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        FocusLog();
    }

    private void BtnFilter_Click(object? sender, EventArgs e)
    {
        if (dtpFrom.Value > dtpTo.Value)
        {
            MessageBox.Show("Başlangıç zamanı bitişten büyük olamaz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        ShowEntries(_recorder.Filter(dtpFrom.Value, dtpTo.Value));
        lblFilterInfo.Text = $"Filtre: {dtpFrom.Value:HH:mm:ss} - {dtpTo.Value:HH:mm:ss}";
        FocusLog();
    }

    private void BtnShowAll_Click(object? sender, EventArgs e)
    {
        ShowEntries(_recorder.Entries);
        lblFilterInfo.Text = "Filtre: yok (tüm kayıtlar)";
        FocusLog();
    }

    // ---------------- Yardımcı metotlar ----------------

    private void ShowEntries(IEnumerable<KeyLogEntry> entries)
    {
        lstLog.BeginUpdate();
        lstLog.Items.Clear();
        foreach (var entry in entries) lstLog.Items.Add(entry);
        lstLog.EndUpdate();
    }

    private void UpdateRecordingIndicator()
    {
        bool on = _recorder.IsRecording;
        pnlIndicator.BackColor = on ? Color.LimeGreen : Color.IndianRed;
        lblStatus.Text = on ? "KAYIT AKTİF" : "KAYIT DURDURULDU";
        lblStatus.ForeColor = on ? Color.DarkGreen : Color.DarkRed;
        btnStart.Enabled = !on;
        btnStop.Enabled = on;
    }

    private void UpdateStatistics()
    {
        lblTotal.Text = $"Toplam tuş: {_recorder.TotalKeyPresses}";
        lstTopKeys.Items.Clear();
        foreach (var (key, count) in _recorder.TopKeys(5))
        {
            lstTopKeys.Items.Add($"{key,-12} {count}");
        }
    }

    /// <summary>
    /// Butona tıklandıktan sonra odak butonda kalırsa SPACE/Enter butonu tetikler.
    /// Bu yüzden odağı listeye veriyoruz.
    /// </summary>
    private void FocusLog() => lstLog.Focus();

    private void PnlIndicator_Paint(object? sender, PaintEventArgs e)
    {
        // Yuvarlak gösterge
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        e.Graphics.Clear(pnlStatus.BackColor);
        using var brush = new SolidBrush(pnlIndicator.BackColor);
        e.Graphics.FillEllipse(brush, 1, 1, pnlIndicator.Width - 3, pnlIndicator.Height - 3);
    }
}
