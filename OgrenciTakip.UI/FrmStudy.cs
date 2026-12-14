using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmStudy : XtraForm
{
    private readonly ICatalogService _catalog;
    private readonly IStudyService _study;
    private readonly UserSession _session;

    private readonly ComboBoxEdit _cmbTopic = new();
    private readonly DateEdit _dtDate = new();
    private readonly SpinEdit _spnMinutes = new();
    private readonly SpinEdit _spnQuestions = new();
    private readonly TextEdit _txtNote = new();
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();

    public FrmStudy(ICatalogService catalog, IStudyService study, UserSession session)
    {
        _catalog = catalog;
        _study = study;
        _session = session;
        Text = "Günlük Soru Takibi";

        var top = new PanelControl { Dock = DockStyle.Top, Height = 104 };

        var lblTopic = new LabelControl { Text = "Konu", Location = new Point(14, 10) };
        _cmbTopic.SetBounds(14, 30, 260, 26);
        _cmbTopic.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbTopic.Properties.Items.AddRange(_catalog.GetTopics().ToArray());
        if (_cmbTopic.Properties.Items.Count > 0) _cmbTopic.SelectedIndex = 0;

        var lblDate = new LabelControl { Text = "Tarih", Location = new Point(284, 10) };
        _dtDate.SetBounds(284, 30, 120, 26);
        _dtDate.DateTime = DateTime.Today;

        var lblMin = new LabelControl { Text = "Süre (dk)", Location = new Point(414, 10) };
        _spnMinutes.SetBounds(414, 30, 95, 26);
        _spnMinutes.Properties.IsFloatValue = false;
        _spnMinutes.Properties.MinValue = 0;
        _spnMinutes.Properties.MaxValue = 1440;
        _spnMinutes.Value = 45;

        var lblQ = new LabelControl { Text = "Çözülen Soru", Location = new Point(519, 10) };
        _spnQuestions.SetBounds(519, 30, 105, 26);
        _spnQuestions.Properties.IsFloatValue = false;
        _spnQuestions.Properties.MinValue = 0;
        _spnQuestions.Properties.MaxValue = 2000;
        _spnQuestions.Value = 25;

        var lblNote = new LabelControl { Text = "Not", Location = new Point(634, 10) };
        _txtNote.SetBounds(634, 30, 230, 26);
        _txtNote.Properties.NullValuePrompt = "Kaynak veya kısa not...";
        UiTheme.StyleInput(_txtNote, UiTheme.BorderSoft, Color.White);

        var btnAdd = new SimpleButton { Text = "+ Kaydet" };
        btnAdd.SetBounds(874, 28, 110, 30);
        UiTheme.StyleFlatButton(btnAdd, UiTheme.OrangeAccent, Color.White, new Font("Segoe UI", 9.5f, FontStyle.Bold));
        btnAdd.Click += (_, _) => AddEntry();

        var btnEdit = new SimpleButton { Text = "Seçili Kaydı Düzenle" };
        btnEdit.SetBounds(14, 66, 175, 28);
        UiTheme.StyleFlatButton(btnEdit, Color.FromArgb(70, 110, 235), Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnEdit.Click += (_, _) => EditSelected();

        var btnDelete = new SimpleButton { Text = "Seçili Kaydı Sil" };
        btnDelete.SetBounds(198, 66, 145, 28);
        UiTheme.StyleFlatButton(btnDelete, UiTheme.LogoutRed, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnDelete.Click += (_, _) => DeleteSelected();

        top.Controls.AddRange(new Control[]
        {
            lblTopic, _cmbTopic, lblDate, _dtDate, lblMin, _spnMinutes,
            lblQ, _spnQuestions, lblNote, _txtNote, btnAdd, btnEdit, btnDelete
        });

        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _view.OptionsBehavior.Editable = false;
        _view.OptionsView.ShowGroupPanel = false;

        var colDate = _view.Columns.AddVisible(nameof(StudyLogItem.StudyDate), "Tarih");
        colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy";
        _view.Columns.AddVisible(nameof(StudyLogItem.Course), "Ders");
        _view.Columns.AddVisible(nameof(StudyLogItem.Topic), "Konu");
        _view.Columns.AddVisible(nameof(StudyLogItem.Minutes), "Süre (dk)");
        _view.Columns.AddVisible(nameof(StudyLogItem.QuestionsSolved), "Çözülen Soru");
        _view.Columns.AddVisible(nameof(StudyLogItem.Note), "Not");

        Controls.Add(_grid);
        Controls.Add(top);
        Load += (_, _) => LoadLogs();
    }

    private void LoadLogs() => _grid.DataSource = _study.GetMyLogs(_session.Id).ToList();

    private void AddEntry()
    {
        if (_cmbTopic.SelectedItem is not TopicListItem topic)
        {
            XtraMessageBox.Show("Lütfen bir konu seçin.");
            return;
        }
        var res = _study.AddLog(_session.Id, topic.Id, _dtDate.DateTime,
            (int)_spnMinutes.Value, (int)_spnQuestions.Value, _txtNote.Text);
        if (!res.Success)
        {
            XtraMessageBox.Show(res.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _txtNote.Text = string.Empty;
        LoadLogs();
    }

    private void EditSelected()
    {
        if (_view.GetFocusedRow() is not StudyLogItem item)
        {
            XtraMessageBox.Show("Önce listeden bir kayıt seçin.");
            return;
        }

        string? minText = XtraInputBox.Show("Yeni süre (dakika):", "Kaydı Düzenle", item.Minutes.ToString());
        if (minText is null || !int.TryParse(minText.Trim(), out int newMin)) return;

        string? qText = XtraInputBox.Show("Yeni çözülen soru sayısı:", "Kaydı Düzenle", item.QuestionsSolved.ToString());
        if (qText is null || !int.TryParse(qText.Trim(), out int newQ)) return;

        string? newNote = XtraInputBox.Show("Not:", "Kaydı Düzenle", item.Note) ?? item.Note;

        var res = _study.UpdateLog(_session.Id, item.Id, newMin, newQ, newNote);
        if (!res.Success)
            XtraMessageBox.Show(res.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        else
            LoadLogs();
    }

    private void DeleteSelected()
    {
        if (_view.GetFocusedRow() is not StudyLogItem item)
        {
            XtraMessageBox.Show("Önce listeden bir kayıt seçin.");
            return;
        }
        if (XtraMessageBox.Show($"{item.StudyDate:dd.MM.yyyy} tarihli {item.Topic} kaydını silmek istiyor musunuz?",
            "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        var res = _study.DeleteLog(_session.Id, item.Id);
        if (!res.Success)
            XtraMessageBox.Show(res.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        else
            LoadLogs();
    }
}
