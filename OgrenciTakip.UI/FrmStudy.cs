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

        Text = "Çalışmalarım";
        ClientSize = new Size(860, 560);
        StartPosition = FormStartPosition.CenterParent;

        var lblTopic = new LabelControl { Text = "Konu", Location = new Point(20, 15) };
        _cmbTopic.SetBounds(20, 36, 300, 24);
        _cmbTopic.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbTopic.Properties.Items.AddRange(_catalog.GetTopics().ToArray());

        var lblDate = new LabelControl { Text = "Tarih", Location = new Point(330, 15) };
        _dtDate.SetBounds(330, 36, 120, 24);
        _dtDate.DateTime = DateTime.Today;

        var lblMinutes = new LabelControl { Text = "Süre (dk)", Location = new Point(460, 15) };
        _spnMinutes.SetBounds(460, 36, 100, 24);
        _spnMinutes.Properties.IsFloatValue = false;
        _spnMinutes.Properties.MinValue = 1;
        _spnMinutes.Properties.MaxValue = 1440;
        _spnMinutes.Value = 30;

        var lblQuestions = new LabelControl { Text = "Çözülen soru", Location = new Point(570, 15) };
        _spnQuestions.SetBounds(570, 36, 100, 24);
        _spnQuestions.Properties.IsFloatValue = false;
        _spnQuestions.Properties.MinValue = 0;
        _spnQuestions.Properties.MaxValue = 5000;
        _spnQuestions.Value = 0;

        var lblNote = new LabelControl { Text = "Not (isteğe bağlı)", Location = new Point(20, 75) };
        _txtNote.SetBounds(20, 96, 650, 24);

        var btnSave = new SimpleButton { Text = "Kaydet" };
        btnSave.SetBounds(690, 36, 150, 84);
        btnSave.Click += (s, e) => SaveLog();

        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _grid.SetBounds(20, 140, 820, 400);
        _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _view.OptionsBehavior.Editable = false;
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ColumnAutoWidth = true;

        var colDate = _view.Columns.AddVisible(nameof(StudyLogItem.StudyDate), "Tarih");
        colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy";
        _view.Columns.AddVisible(nameof(StudyLogItem.Course), "Ders");
        _view.Columns.AddVisible(nameof(StudyLogItem.Topic), "Konu");
        _view.Columns.AddVisible(nameof(StudyLogItem.Minutes), "Süre (dk)");
        _view.Columns.AddVisible(nameof(StudyLogItem.QuestionsSolved), "Soru");
        _view.Columns.AddVisible(nameof(StudyLogItem.Note), "Not");

        Controls.AddRange(new Control[]
        {
            lblTopic, _cmbTopic, lblDate, _dtDate, lblMinutes, _spnMinutes,
            lblQuestions, _spnQuestions, lblNote, _txtNote, btnSave, _grid
        });

        Load += (s, e) =>
        {
            if (_cmbTopic.Properties.Items.Count == 0)
                XtraMessageBox.Show("Henüz ders/konu tanımlanmamış. Önce yönetici ya da koç ders ve konu eklemeli.");
            LoadLogs();
        };
    }

    private void LoadLogs()
    {
        _grid.DataSource = _study.GetLogs(_session.Id).ToList();
    }

    private void SaveLog()
    {
        if (_cmbTopic.SelectedItem is not TopicListItem topic)
        {
            XtraMessageBox.Show("Önce bir konu seçin.");
            return;
        }

        var result = _study.AddLog(_session.Id, topic.Id, _dtDate.DateTime,
                                   (int)_spnMinutes.Value, (int)_spnQuestions.Value, _txtNote.Text);

        if (!result.Success)
        {
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _txtNote.Text = string.Empty;
        LoadLogs();
    }
}
