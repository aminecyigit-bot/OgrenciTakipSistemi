using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmCoaching : XtraForm
{
    private readonly IPlannerService _planner;
    private readonly IStudentService _students;
    private readonly UserSession _session;

    private readonly GridControl _gridNotes = new();
    private readonly GridView _viewNotes = new();
    private readonly ComboBoxEdit _cmbStudent = new();
    private readonly TextEdit _txtSummary = new();
    private readonly TextEdit _txtNextGoal = new();

    public FrmCoaching(IPlannerService planner, IStudentService students, UserSession session)
    {
        _planner = planner;
        _students = students;
        _session = session;
        Text = "Koçluk";
        BackColor = UiTheme.PageBg;

        var header = new PanelControl { Dock = DockStyle.Top, Height = _session.IsStudent ? 44 : 134 };
        var lblHeader = new LabelControl { Text = "💬 Koçluk Görüşme Notları", Location = new Point(12, 12) };
        lblHeader.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        lblHeader.Appearance.ForeColor = UiTheme.NavyDark;
        header.Controls.Add(lblHeader);

        if (!_session.IsStudent)
        {
            var lblSt = new LabelControl { Text = "Öğrenci:", Location = new Point(12, 46) };
            _cmbStudent.SetBounds(115, 42, 240, 26);
            _cmbStudent.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            foreach (var s in _students.GetStudents(_session))
                _cmbStudent.Properties.Items.Add(new StudentChoice(s.StudentProfileId, s.FullName));
            if (_cmbStudent.Properties.Items.Count > 0) _cmbStudent.SelectedIndex = 0;

            var lblSum = new LabelControl { Text = "Görüşme Özeti:", Location = new Point(12, 76) };
            _txtSummary.SetBounds(115, 72, 520, 24);
            UiTheme.StyleInput(_txtSummary, UiTheme.BorderSoft, Color.White);

            var lblGoal = new LabelControl { Text = "Sonraki Hedef:", Location = new Point(12, 104) };
            _txtNextGoal.SetBounds(115, 100, 390, 24);
            UiTheme.StyleInput(_txtNextGoal, UiTheme.BorderSoft, Color.White);

            var btnAddNote = new SimpleButton { Text = "+ Not Ekle" };
            btnAddNote.SetBounds(515, 98, 120, 28);
            UiTheme.StyleFlatButton(btnAddNote, UiTheme.NavySoft, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
            btnAddNote.Click += (_, _) => AddCoachingNote();

            header.Controls.AddRange(new Control[]
            {
                lblSt, _cmbStudent, lblSum, _txtSummary, lblGoal, _txtNextGoal, btnAddNote
            });
        }

        _gridNotes.Dock = DockStyle.Fill;
        _gridNotes.MainView = _viewNotes;
        _gridNotes.ViewCollection.Add(_viewNotes);
        _viewNotes.GridControl = _gridNotes;
        _viewNotes.OptionsBehavior.Editable = false;
        _viewNotes.OptionsView.ShowGroupPanel = false;
        _viewNotes.OptionsView.RowAutoHeight = true;

        var colDate = _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.MeetingDate), "Tarih");
        colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy";

        if (_session.IsStudent)
            _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.CoachName), "Koç");
        else
            _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.StudentName), "Öğrenci");

        var memoNotes = new RepositoryItemMemoEdit { WordWrap = true, ScrollBars = ScrollBars.None };
        _gridNotes.RepositoryItems.Add(memoNotes);

        var colSummary = _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.Summary), "Görüşme Özeti");
        colSummary.ColumnEdit = memoNotes;

        var colGoal = _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.NextGoal), "Sonraki Hedef");
        colGoal.ColumnEdit = memoNotes;

        Controls.Add(_gridNotes);
        Controls.Add(header);
        Load += (_, _) => LoadNotes();
    }

    private void LoadNotes()
    {
        _gridNotes.DataSource = _planner.GetCoachingNotes(_session).ToList();
        _viewNotes.LayoutChanged();
    }

    private void AddCoachingNote()
    {
        if (_cmbStudent.SelectedItem is not StudentChoice st)
        {
            XtraMessageBox.Show("Lütfen bir öğrenci seçin.");
            return;
        }
        var res = _planner.AddCoachingNote(_session, st.ProfileId, DateTime.Today, _txtSummary.Text, _txtNextGoal.Text);
        if (!res.Success)
        {
            XtraMessageBox.Show(res.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _txtSummary.Text = _txtNextGoal.Text = string.Empty;
        LoadNotes();
    }

    private sealed record StudentChoice(int ProfileId, string FullName)
    {
        public override string ToString() => FullName;
    }
}
