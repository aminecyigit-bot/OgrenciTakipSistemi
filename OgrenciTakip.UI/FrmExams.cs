using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Scoring;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmExams : XtraForm
{
    private readonly IExamService _exams;
    private readonly UserSession _session;

    private readonly TextEdit _txtName = new();
    private readonly ComboBoxEdit _cmbType = new();
    private readonly ComboBoxEdit _cmbField = new();
    private readonly DateEdit _dtDate = new();
    private readonly SpinEdit _spnTotal = new();
    private readonly SpinEdit _spnCorrect = new();
    private readonly SpinEdit _spnWrong = new();
    private readonly TextEdit _txtBlank = new();
    private readonly LabelControl _lblPreview = new();
    private readonly LabelControl _lblSummary = new();

    private readonly GridControl _grid = new();
    private readonly GridView _view = new();

    public FrmExams(IExamService exams, UserSession session)
    {
        _exams = exams;
        _session = session;

        Text = session.IsStudent ? "Deneme Sınavlarım" : "Deneme Sonuçları ve Performans";
        ClientSize = new Size(1040, 640);

        PanelControl? pnlEntry = null;

        if (session.IsStudent)
        {
            pnlEntry = new PanelControl { Dock = DockStyle.Top, Height = 128 };

            var lblName = new LabelControl { Text = "Deneme Adı", Location = new Point(14, 12) };
            _txtName.SetBounds(14, 32, 195, 24);

            var lblType = new LabelControl { Text = "Sınav Türü", Location = new Point(217, 12) };
            _cmbType.SetBounds(217, 32, 95, 24);
            _cmbType.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbType.Properties.Items.AddRange(ExamScoringFactory.All.Select(s => s.ExamType).ToArray());
            _cmbType.SelectedIndex = 0;

            var lblField = new LabelControl { Text = "Alan (AYT)", Location = new Point(320, 12) };
            _cmbField.SetBounds(320, 32, 120, 24);
            _cmbField.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbField.Properties.Items.AddRange(ExamScoringFactory.AytFields);
            _cmbField.SelectedIndex = 0;
            _cmbField.Enabled = false;

            var lblDate = new LabelControl { Text = "Tarih", Location = new Point(448, 12) };
            _dtDate.SetBounds(448, 32, 105, 24);
            _dtDate.DateTime = DateTime.Today;

            var lblTotal = new LabelControl { Text = "Toplam", Location = new Point(561, 12) };
            SetupSpin(_spnTotal, 561, 32, 65, 120);

            var lblCorrect = new LabelControl { Text = "Doğru", Location = new Point(634, 12) };
            SetupSpin(_spnCorrect, 634, 32, 65, 0);

            var lblWrong = new LabelControl { Text = "Yanlış", Location = new Point(707, 12) };
            SetupSpin(_spnWrong, 707, 32, 65, 0);

            var lblBlank = new LabelControl { Text = "Boş (Oto)", Location = new Point(780, 12) };
            _txtBlank.SetBounds(780, 32, 65, 24);
            _txtBlank.Properties.ReadOnly = true;
            _txtBlank.Properties.Appearance.BackColor = Color.FromArgb(232, 236, 252);
            _txtBlank.Properties.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            _txtBlank.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            var btnSave = new SimpleButton { Text = "Denemeyi Kaydet" };
            btnSave.SetBounds(856, 26, 150, 34);
            btnSave.Appearance.BackColor = Color.FromArgb(70, 110, 235);
            btnSave.Appearance.ForeColor = Color.White;
            btnSave.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnSave.Click += (s, e) => SaveExam();

            _lblPreview.Location = new Point(14, 72);
            _lblPreview.AutoSizeMode = LabelAutoSizeMode.Horizontal;
            _lblPreview.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            _cmbType.SelectedIndexChanged += (s, e) => OnExamTypeChanged();
            _spnTotal.EditValueChanged += (s, e) => UpdatePreview();
            _spnCorrect.EditValueChanged += (s, e) => UpdatePreview();
            _spnWrong.EditValueChanged += (s, e) => UpdatePreview();

            pnlEntry.Controls.AddRange(new Control[]
            {
                lblName, _txtName, lblType, _cmbType, lblField, _cmbField, lblDate, _dtDate,
                lblTotal, _spnTotal, lblCorrect, _spnCorrect, lblWrong, _spnWrong,
                lblBlank, _txtBlank, btnSave, _lblPreview
            });

            OnExamTypeChanged();
        }

        // Araç çubuğu (Özet + Sil + Excel'e Aktar)
        var pnlTools = new PanelControl { Dock = DockStyle.Top, Height = 48 };

        _lblSummary.Location = new Point(16, 15);
        _lblSummary.AutoSizeMode = LabelAutoSizeMode.Horizontal;
        _lblSummary.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _lblSummary.Appearance.ForeColor = Color.FromArgb(55, 62, 150);

        var btnExcel = new SimpleButton { Text = "Excel'e Aktar (.xlsx)" };
        btnExcel.SetBounds(840, 8, 165, 32);
        btnExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExcel.Appearance.BackColor = Color.FromArgb(25, 150, 105);
        btnExcel.Appearance.ForeColor = Color.White;
        btnExcel.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnExcel.Click += (s, e) => ExportExcel();

        pnlTools.Controls.AddRange(new Control[] { _lblSummary, btnExcel });

        if (session.IsStudent || session.IsAdmin)
        {
            var btnDelete = new SimpleButton { Text = "Seçili Kaydı Sil" };
            btnDelete.SetBounds(695, 8, 135, 32);
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Click += (s, e) => DeleteSelected();
            pnlTools.Controls.Add(btnDelete);
        }

        // Grid
        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _view.OptionsBehavior.Editable = false;
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ColumnAutoWidth = true;

        if (!session.IsStudent)
        {
            _view.Columns.AddVisible(nameof(ExamResultItem.StudentName), "Öğrenci");
            _view.Columns.AddVisible(nameof(ExamResultItem.StudentNumber), "Öğrenci No");
        }

        var colDate = _view.Columns.AddVisible(nameof(ExamResultItem.ExamDate), "Tarih");
        colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy";

        _view.Columns.AddVisible(nameof(ExamResultItem.ExamName), "Deneme Adı");
        _view.Columns.AddVisible(nameof(ExamResultItem.ExamType), "Tür");
        _view.Columns.AddVisible(nameof(ExamResultItem.Field), "Alan");
        _view.Columns.AddVisible(nameof(ExamResultItem.TotalQuestions), "Toplam");
        _view.Columns.AddVisible(nameof(ExamResultItem.CorrectCount), "Doğru");
        _view.Columns.AddVisible(nameof(ExamResultItem.WrongCount), "Yanlış");
        _view.Columns.AddVisible(nameof(ExamResultItem.BlankCount), "Boş");

        var colNet = _view.Columns.AddVisible(nameof(ExamResultItem.NetScore), "Net");
        colNet.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        colNet.DisplayFormat.FormatString = "n2";

        Controls.Add(_grid);
        Controls.Add(pnlTools);
        if (pnlEntry is not null)
            Controls.Add(pnlEntry);

        Load += (s, e) => LoadData();
    }

    private static void SetupSpin(SpinEdit spn, int x, int y, int width, int initialValue)
    {
        spn.SetBounds(x, y, width, 24);
        spn.Properties.IsFloatValue = false;
        spn.Properties.MinValue = 0;
        spn.Properties.MaxValue = 300;
        spn.Value = initialValue;
    }

    private void OnExamTypeChanged()
    {
        var strategy = ExamScoringFactory.Resolve(_cmbType.Text);
        _cmbField.Enabled = strategy.RequiresField;

        if (strategy.FixedTotalQuestions.HasValue)
        {
            _spnTotal.Value = strategy.FixedTotalQuestions.Value;
            _spnTotal.Enabled = false;
        }
        else
        {
            _spnTotal.Enabled = true;
            if (_spnTotal.Value == 0) _spnTotal.Value = 40;
        }

        UpdatePreview();
    }

    private void UpdatePreview()
    {
        var strategy = ExamScoringFactory.Resolve(_cmbType.Text);
        int total = strategy.FixedTotalQuestions ?? (int)_spnTotal.Value;
        int correct = (int)_spnCorrect.Value;
        int wrong = (int)_spnWrong.Value;
        int blank = total - (correct + wrong);

        if (blank < 0)
        {
            _txtBlank.Text = "HATA";
            _lblPreview.Appearance.ForeColor = Color.Firebrick;
            _lblPreview.Text = $"Uyarı: Doğru + Yanlış ({correct + wrong}), toplam soru sayısını ({total}) aşıyor!";
            return;
        }

        _txtBlank.Text = blank.ToString();
        double net = strategy.CalculateNet(correct, wrong);
        _lblPreview.Appearance.ForeColor = Color.FromArgb(25, 145, 100);
        _lblPreview.Text = $"Kural: {strategy.RuleDescription}   |   Otomatik Boş: {blank}   |   Hesaplanan Net: {net:F2}";
    }

    private void LoadData()
    {
        var list = _exams.GetResults(_session).ToList();
        _grid.DataSource = list;

        if (list.Count == 0)
        {
            _lblSummary.Text = "Henüz deneme kaydı bulunmuyor.";
        }
        else
        {
            double avg = list.Average(x => x.NetScore);
            double best = list.Max(x => x.NetScore);
            _lblSummary.Text = $"Toplam {list.Count} deneme   •   Ortalama Net: {avg:F2}   •   En Yüksek Net: {best:F2}";
        }
    }

    private void SaveExam()
    {
        string? field = _cmbField.Enabled ? _cmbField.Text : null;
        var result = _exams.AddResult(
            _session,
            _txtName.Text,
            _cmbType.Text,
            field,
            _dtDate.DateTime,
            (int)_spnTotal.Value,
            (int)_spnCorrect.Value,
            (int)_spnWrong.Value);

        if (!result.Success)
        {
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        XtraMessageBox.Show(result.Message, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        _txtName.Text = string.Empty;
        _spnCorrect.Value = 0;
        _spnWrong.Value = 0;
        UpdatePreview();
        LoadData();
    }

    private void DeleteSelected()
    {
        if (_view.GetFocusedRow() is not ExamResultItem item)
        {
            XtraMessageBox.Show("Önce listeden bir kayıt seçin.");
            return;
        }

        var ask = XtraMessageBox.Show($"'{item.ExamName}' kaydını silmek istiyor musunuz?", "Onay",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (ask != DialogResult.Yes) return;

        var result = _exams.DeleteResult(_session, item.Id);
        if (!result.Success)
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        LoadData();
    }

    private void ExportExcel()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"Deneme_Sonuclari_{DateTime.Today:yyyyMMdd}.xlsx"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        _grid.ExportToXlsx(dialog.FileName);
        XtraMessageBox.Show("Excel dosyası oluşturuldu:\n" + dialog.FileName, "Dışa Aktarma",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
