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
    private readonly DateEdit _dtDate = new();
    private readonly SpinEdit _spnCorrect = new();
    private readonly SpinEdit _spnWrong = new();
    private readonly SpinEdit _spnBlank = new();
    private readonly LabelControl _lblPreview = new();
    private readonly LabelControl _lblSummary = new();

    private readonly GridControl _grid = new();
    private readonly GridView _view = new();

    public FrmExams(IExamService exams, UserSession session)
    {
        _exams = exams;
        _session = session;

        Text = session.IsStudent ? "Deneme Sınavlarım" : "Deneme Sonuçları ve Performans";
        ClientSize = new Size(980, 620);

        int gridTop = 56;

        // Öğrenci ise üstte yeni deneme giriş paneli göster
        if (session.IsStudent)
        {
            var pnlEntry = new PanelControl { Dock = DockStyle.Top, Height = 128 };

            var lblName = new LabelControl { Text = "Deneme Adı", Location = new Point(16, 12) };
            _txtName.SetBounds(16, 32, 230, 24);

            var lblType = new LabelControl { Text = "Sınav Türü (Strateji)", Location = new Point(256, 12) };
            _cmbType.SetBounds(256, 32, 115, 24);
            _cmbType.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbType.Properties.Items.AddRange(ExamScoringFactory.All.Select(s => s.ExamType).ToArray());
            _cmbType.SelectedIndex = 0;

            var lblDate = new LabelControl { Text = "Tarih", Location = new Point(381, 12) };
            _dtDate.SetBounds(381, 32, 115, 24);
            _dtDate.DateTime = DateTime.Today;

            var lblCorrect = new LabelControl { Text = "Doğru", Location = new Point(506, 12) };
            SetupSpin(_spnCorrect, 506, 32);

            var lblWrong = new LabelControl { Text = "Yanlış", Location = new Point(586, 12) };
            SetupSpin(_spnWrong, 586, 32);

            var lblBlank = new LabelControl { Text = "Boş", Location = new Point(666, 12) };
            SetupSpin(_spnBlank, 666, 32);

            var btnSave = new SimpleButton { Text = "Denemeyi Kaydet" };
            btnSave.SetBounds(752, 26, 155, 34);
            btnSave.Appearance.BackColor = Color.FromArgb(30, 100, 200);
            btnSave.Appearance.ForeColor = Color.White;
            btnSave.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnSave.Click += (s, e) => SaveExam();

            _lblPreview.Location = new Point(16, 72);
            _lblPreview.AutoSizeMode = LabelAutoSizeMode.Horizontal;
            _lblPreview.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _lblPreview.Appearance.ForeColor = Color.FromArgb(22, 130, 95);

            _cmbType.SelectedIndexChanged += (s, e) => UpdatePreview();
            _spnCorrect.EditValueChanged += (s, e) => UpdatePreview();
            _spnWrong.EditValueChanged += (s, e) => UpdatePreview();

            pnlEntry.Controls.AddRange(new Control[]
            {
                lblName, _txtName, lblType, _cmbType, lblDate, _dtDate,
                lblCorrect, _spnCorrect, lblWrong, _spnWrong, lblBlank, _spnBlank,
                btnSave, _lblPreview
            });

            Controls.Add(pnlEntry);
            UpdatePreview();
        }

        // Araç çubuğu (Özet + Sil + Excel'e Aktar)
        var pnlTools = new PanelControl { Dock = DockStyle.Top, Height = 48 };

        _lblSummary.Location = new Point(16, 15);
        _lblSummary.AutoSizeMode = LabelAutoSizeMode.Horizontal;
        _lblSummary.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _lblSummary.Appearance.ForeColor = Color.FromArgb(24, 42, 74);

        var btnExcel = new SimpleButton { Text = "Excel'e Aktar (.xlsx)" };
        btnExcel.SetBounds(760, 8, 165, 32);
        btnExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExcel.Appearance.BackColor = Color.FromArgb(22, 135, 85);
        btnExcel.Appearance.ForeColor = Color.White;
        btnExcel.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnExcel.Click += (s, e) => ExportExcel();

        pnlTools.Controls.AddRange(new Control[] { _lblSummary, btnExcel });

        if (session.IsStudent || session.IsAdmin)
        {
            var btnDelete = new SimpleButton { Text = "Seçili Kaydı Sil" };
            btnDelete.SetBounds(615, 8, 135, 32);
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
        _view.Columns.AddVisible(nameof(ExamResultItem.CorrectCount), "Doğru");
        _view.Columns.AddVisible(nameof(ExamResultItem.WrongCount), "Yanlış");
        _view.Columns.AddVisible(nameof(ExamResultItem.BlankCount), "Boş");

        var colNet = _view.Columns.AddVisible(nameof(ExamResultItem.NetScore), "Net");
        colNet.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        colNet.DisplayFormat.FormatString = "n2";

        Controls.Add(_grid);
        Controls.Add(pnlTools);
        // Öğrenci giriş paneli varsa en üste yerleştir
        if (Controls.Count > 2)
            Controls[0].BringToFront();

        Load += (s, e) => LoadData();
    }

    private static void SetupSpin(SpinEdit spn, int x, int y)
    {
        spn.SetBounds(x, y, 70, 24);
        spn.Properties.IsFloatValue = false;
        spn.Properties.MinValue = 0;
        spn.Properties.MaxValue = 300;
        spn.Value = 0;
    }

    private void UpdatePreview()
    {
        var strategy = ExamScoringFactory.Resolve(_cmbType.Text);
        double net = strategy.CalculateNet((int)_spnCorrect.Value, (int)_spnWrong.Value);
        _lblPreview.Text = $"Kural: {strategy.RuleDescription}   |   Hesaplanan Net: {net:F2}";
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
        var result = _exams.AddResult(
            _session,
            _txtName.Text,
            _cmbType.Text,
            _dtDate.DateTime,
            (int)_spnCorrect.Value,
            (int)_spnWrong.Value,
            (int)_spnBlank.Value);

        if (!result.Success)
        {
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        XtraMessageBox.Show(result.Message, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        _txtName.Text = string.Empty;
        _spnCorrect.Value = 0;
        _spnWrong.Value = 0;
        _spnBlank.Value = 0;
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
