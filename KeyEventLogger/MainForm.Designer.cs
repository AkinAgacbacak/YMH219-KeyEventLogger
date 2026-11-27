namespace KeyEventLogger;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlStatus = new Panel();
        pnlIndicator = new Panel();
        lblStatus = new Label();
        lblLastKey = new Label();
        lblInfo = new Label();
        lstLog = new ListBox();
        btnStart = new Button();
        btnStop = new Button();
        btnClear = new Button();
        btnSave = new Button();
        chkKeyUp = new CheckBox();
        grpStats = new GroupBox();
        lblTotal = new Label();
        lblTop = new Label();
        lstTopKeys = new ListBox();
        grpFilter = new GroupBox();
        lblFrom = new Label();
        dtpFrom = new DateTimePicker();
        lblTo = new Label();
        dtpTo = new DateTimePicker();
        btnFilter = new Button();
        btnShowAll = new Button();
        lblFilterInfo = new Label();
        pnlStatus.SuspendLayout();
        grpStats.SuspendLayout();
        grpFilter.SuspendLayout();
        SuspendLayout();
        //
        // pnlStatus
        //
        pnlStatus.BackColor = Color.FromArgb(240, 243, 248);
        pnlStatus.BorderStyle = BorderStyle.FixedSingle;
        pnlStatus.Controls.Add(pnlIndicator);
        pnlStatus.Controls.Add(lblStatus);
        pnlStatus.Controls.Add(lblLastKey);
        pnlStatus.Controls.Add(lblInfo);
        pnlStatus.Dock = DockStyle.Top;
        pnlStatus.Size = new Size(900, 70);
        //
        // pnlIndicator
        //
        pnlIndicator.BackColor = Color.IndianRed;
        pnlIndicator.Location = new Point(15, 14);
        pnlIndicator.Size = new Size(26, 26);
        pnlIndicator.Paint += PnlIndicator_Paint;
        //
        // lblStatus
        //
        lblStatus.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblStatus.Location = new Point(48, 10);
        lblStatus.Size = new Size(300, 32);
        lblStatus.Text = "KAYIT DURDURULDU";
        //
        // lblLastKey
        //
        lblLastKey.Font = new Font("Segoe UI", 12F);
        lblLastKey.Location = new Point(600, 12);
        lblLastKey.Size = new Size(280, 28);
        lblLastKey.Text = "Son tuş: -";
        lblLastKey.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblInfo
        //
        lblInfo.Font = new Font("Segoe UI", 8.5F);
        lblInfo.ForeColor = Color.DimGray;
        lblInfo.Location = new Point(48, 42);
        lblInfo.Size = new Size(830, 20);
        lblInfo.Text = "Eğitsel uygulama: tuşlar yalnızca bu pencere aktifken kaydedilir. Global hook, arka plan çalışması veya ağ gönderimi yoktur.";
        //
        // lstLog
        //
        lstLog.Font = new Font("Consolas", 10F);
        lstLog.HorizontalScrollbar = true;
        lstLog.IntegralHeight = false;
        lstLog.Location = new Point(12, 82);
        lstLog.Size = new Size(560, 500);
        lstLog.TabIndex = 0;
        //
        // btnStart
        //
        btnStart.BackColor = Color.FromArgb(220, 245, 220);
        btnStart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnStart.Location = new Point(588, 82);
        btnStart.Size = new Size(145, 40);
        btnStart.TabStop = false;
        btnStart.Text = "▶ Başlat";
        btnStart.UseVisualStyleBackColor = false;
        btnStart.Click += BtnStart_Click;
        //
        // btnStop
        //
        btnStop.BackColor = Color.FromArgb(250, 225, 225);
        btnStop.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnStop.Location = new Point(741, 82);
        btnStop.Size = new Size(145, 40);
        btnStop.TabStop = false;
        btnStop.Text = "■ Durdur";
        btnStop.UseVisualStyleBackColor = false;
        btnStop.Click += BtnStop_Click;
        //
        // btnClear
        //
        btnClear.Font = new Font("Segoe UI", 10F);
        btnClear.Location = new Point(588, 128);
        btnClear.Size = new Size(145, 36);
        btnClear.TabStop = false;
        btnClear.Text = "Temizle";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += BtnClear_Click;
        //
        // btnSave
        //
        btnSave.Font = new Font("Segoe UI", 10F);
        btnSave.Location = new Point(741, 128);
        btnSave.Size = new Size(145, 36);
        btnSave.TabStop = false;
        btnSave.Text = ".txt Kaydet";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += BtnSave_Click;
        //
        // chkKeyUp
        //
        chkKeyUp.Font = new Font("Segoe UI", 9.5F);
        chkKeyUp.Location = new Point(590, 170);
        chkKeyUp.Size = new Size(296, 26);
        chkKeyUp.TabStop = false;
        chkKeyUp.Text = "KeyUp olaylarını da kaydet";
        //
        // grpStats
        //
        grpStats.Controls.Add(lblTotal);
        grpStats.Controls.Add(lblTop);
        grpStats.Controls.Add(lstTopKeys);
        grpStats.Font = new Font("Segoe UI", 9.5F);
        grpStats.Location = new Point(588, 202);
        grpStats.Size = new Size(298, 190);
        grpStats.Text = "İstatistik";
        //
        // lblTotal
        //
        lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTotal.Location = new Point(10, 24);
        lblTotal.Size = new Size(280, 24);
        lblTotal.Text = "Toplam tuş: 0";
        //
        // lblTop
        //
        lblTop.Location = new Point(10, 50);
        lblTop.Size = new Size(280, 20);
        lblTop.Text = "En sık kullanılan 5 tuş:";
        //
        // lstTopKeys
        //
        lstTopKeys.Font = new Font("Consolas", 10F);
        lstTopKeys.IntegralHeight = false;
        lstTopKeys.Location = new Point(10, 72);
        lstTopKeys.SelectionMode = SelectionMode.None;
        lstTopKeys.Size = new Size(278, 108);
        lstTopKeys.TabStop = false;
        //
        // grpFilter
        //
        grpFilter.Controls.Add(lblFrom);
        grpFilter.Controls.Add(dtpFrom);
        grpFilter.Controls.Add(lblTo);
        grpFilter.Controls.Add(dtpTo);
        grpFilter.Controls.Add(btnFilter);
        grpFilter.Controls.Add(btnShowAll);
        grpFilter.Controls.Add(lblFilterInfo);
        grpFilter.Font = new Font("Segoe UI", 9.5F);
        grpFilter.Location = new Point(588, 400);
        grpFilter.Size = new Size(298, 182);
        grpFilter.Text = "Tarih/Saat Filtresi";
        //
        // lblFrom
        //
        lblFrom.Location = new Point(10, 30);
        lblFrom.Size = new Size(70, 22);
        lblFrom.Text = "Başlangıç";
        //
        // dtpFrom
        //
        dtpFrom.CustomFormat = "dd.MM.yyyy HH:mm:ss";
        dtpFrom.Format = DateTimePickerFormat.Custom;
        dtpFrom.Location = new Point(85, 26);
        dtpFrom.Size = new Size(203, 29);
        dtpFrom.TabStop = false;
        //
        // lblTo
        //
        lblTo.Location = new Point(10, 66);
        lblTo.Size = new Size(70, 22);
        lblTo.Text = "Bitiş";
        //
        // dtpTo
        //
        dtpTo.CustomFormat = "dd.MM.yyyy HH:mm:ss";
        dtpTo.Format = DateTimePickerFormat.Custom;
        dtpTo.Location = new Point(85, 62);
        dtpTo.Size = new Size(203, 29);
        dtpTo.TabStop = false;
        //
        // btnFilter
        //
        btnFilter.Location = new Point(10, 102);
        btnFilter.Size = new Size(135, 34);
        btnFilter.TabStop = false;
        btnFilter.Text = "Filtrele";
        btnFilter.UseVisualStyleBackColor = true;
        btnFilter.Click += BtnFilter_Click;
        //
        // btnShowAll
        //
        btnShowAll.Location = new Point(153, 102);
        btnShowAll.Size = new Size(135, 34);
        btnShowAll.TabStop = false;
        btnShowAll.Text = "Tümünü Göster";
        btnShowAll.UseVisualStyleBackColor = true;
        btnShowAll.Click += BtnShowAll_Click;
        //
        // lblFilterInfo
        //
        lblFilterInfo.ForeColor = Color.DimGray;
        lblFilterInfo.Location = new Point(10, 145);
        lblFilterInfo.Size = new Size(278, 22);
        lblFilterInfo.Text = "Filtre: yok (tüm kayıtlar)";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(900, 595);
        Controls.Add(pnlStatus);
        Controls.Add(lstLog);
        Controls.Add(btnStart);
        Controls.Add(btnStop);
        Controls.Add(btnClear);
        Controls.Add(btnSave);
        Controls.Add(chkKeyUp);
        Controls.Add(grpStats);
        Controls.Add(grpFilter);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Key Event Logger (Eğitsel)";
        KeyDown += MainForm_KeyDown;
        KeyUp += MainForm_KeyUp;
        pnlStatus.ResumeLayout(false);
        grpStats.ResumeLayout(false);
        grpFilter.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlStatus;
    private Panel pnlIndicator;
    private Label lblStatus;
    private Label lblLastKey;
    private Label lblInfo;
    private ListBox lstLog;
    private Button btnStart;
    private Button btnStop;
    private Button btnClear;
    private Button btnSave;
    private CheckBox chkKeyUp;
    private GroupBox grpStats;
    private Label lblTotal;
    private Label lblTop;
    private ListBox lstTopKeys;
    private GroupBox grpFilter;
    private Label lblFrom;
    private DateTimePicker dtpFrom;
    private Label lblTo;
    private DateTimePicker dtpTo;
    private Button btnFilter;
    private Button btnShowAll;
    private Label lblFilterInfo;
}
