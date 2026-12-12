using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

// Pomodoro Odak Sayacı (Bittiğinde çalışma kaydına otomatik ekler)
public class FrmPomodoro : XtraForm
{
    private readonly ICatalogService _catalog;
    private readonly IStudyService _study;
    private readonly UserSession _session;

    private readonly ComboBoxEdit _cmbTopic = new();
    private readonly LabelControl _lblTimer = new();
    private readonly SimpleButton _btnStartPause = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };

    private int _remainingSeconds = 25 * 60;
    private bool _running;

    public FrmPomodoro(ICatalogService catalog, IStudyService study, UserSession session)
    {
        _catalog = catalog;
        _study = study;
        _session = session;

        Text = "Pomodoro Odak Sayacı";
        BackColor = Color.FromArgb(246, 246, 251);

        var card = new PanelControl { Size = new Size(480, 360), Location = new Point(220, 90) };
        card.Appearance.BackColor = Color.White;
        card.Appearance.Options.UseBackColor = true;

        var lblHead = new LabelControl { Text = "25 Dakika Odaklı Çalışma", Location = new Point(125, 24) };
        lblHead.Appearance.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        lblHead.Appearance.ForeColor = Color.FromArgb(66, 74, 128);

        _cmbTopic.SetBounds(60, 68, 360, 26);
        _cmbTopic.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbTopic.Properties.Items.AddRange(_catalog.GetTopics().ToArray());
        if (_cmbTopic.Properties.Items.Count > 0) _cmbTopic.SelectedIndex = 0;

        _lblTimer.Text = "25:00";
        _lblTimer.SetBounds(60, 115, 360, 95);
        _lblTimer.AutoSizeMode = LabelAutoSizeMode.None;
        _lblTimer.Appearance.Font = new Font("Segoe UI", 44, FontStyle.Bold);
        _lblTimer.Appearance.ForeColor = Color.FromArgb(230, 120, 85);
        _lblTimer.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

        _btnStartPause.Text = "Başlat";
        _btnStartPause.SetBounds(60, 230, 172, 42);
        _btnStartPause.Appearance.BackColor = Color.FromArgb(66, 74, 128);
        _btnStartPause.Appearance.ForeColor = Color.White;
        _btnStartPause.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        _btnStartPause.Click += (s, e) => ToggleTimer();

        var btnReset = new SimpleButton { Text = "Sıfırla (25 dk)" };
        btnReset.SetBounds(248, 230, 172, 42);
        btnReset.Click += (s, e) => ResetTimer();

        var btnSaveNow = new SimpleButton { Text = "Geçen Süreyi Çalışmalarıma Kaydet" };
        btnSaveNow.SetBounds(60, 286, 360, 38);
        btnSaveNow.Appearance.BackColor = Color.FromArgb(88, 170, 130);
        btnSaveNow.Appearance.ForeColor = Color.White;
        btnSaveNow.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnSaveNow.Click += (s, e) => SaveElapsed();

        card.Controls.AddRange(new Control[] { lblHead, _cmbTopic, _lblTimer, _btnStartPause, btnReset, btnSaveNow });
        Controls.Add(card);

        _timer.Tick += (s, e) => OnTick();
        FormClosing += (s, e) => _timer.Stop();
    }

    private void ToggleTimer()
    {
        _running = !_running;
        _btnStartPause.Text = _running ? "Duraklat" : "Devam Et";
        if (_running) _timer.Start(); else _timer.Stop();
    }

    private void ResetTimer()
    {
        _timer.Stop();
        _running = false;
        _remainingSeconds = 25 * 60;
        _btnStartPause.Text = "Başlat";
        _lblTimer.Text = "25:00";
    }

    private void OnTick()
    {
        if (_remainingSeconds > 0)
        {
            _remainingSeconds--;
            _lblTimer.Text = $"{_remainingSeconds / 60:D2}:{_remainingSeconds % 60:D2}";
            return;
        }

        _timer.Stop();
        _running = false;
        SaveElapsed(25);
        ResetTimer();
    }

    private void SaveElapsed(int? forcedMinutes = null)
    {
        if (_cmbTopic.SelectedItem is not TopicListItem topic)
        {
            XtraMessageBox.Show("Önce bir konu seçin.");
            return;
        }

        int elapsed = forcedMinutes ?? Math.Max(1, (25 * 60 - _remainingSeconds) / 60);
        var res = _study.AddLog(_session.Id, topic.Id, DateTime.Today, elapsed, 0, "Pomodoro odak oturumu");
        XtraMessageBox.Show(res.Success ? $"{elapsed} dakikalık Pomodoro çalışması kaydedildi!" : res.Message,
            "Pomodoro", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
