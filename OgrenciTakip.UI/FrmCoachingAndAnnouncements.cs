using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public sealed record AnnouncementDisplayRow(
    int Id,
    DateTime CreatedAt,
    string Audience,
    string Title,
    string Content);

public class FrmCoachingAndAnnouncements : XtraForm
{
    private readonly IPlannerService _planner;
    private readonly IStudentService _students;
    private readonly UserSession _session;

    // Sol panel: Kocluk gorusme notlari
    private readonly GridControl _gridNotes = new();
    private readonly GridView _viewNotes = new();
    private readonly ComboBoxEdit _cmbStudent = new();
    private readonly TextEdit _txtSummary = new();
    private readonly TextEdit _txtNextGoal = new();

    // Sag panel: Sistem duyurulari
    private readonly GridControl _gridAnn = new();
    private readonly GridView _viewAnn = new();
    private readonly ComboBoxEdit _cmbAudience = new();
    private readonly TextEdit _txtAnnTitle = new();
    private readonly MemoEdit _txtAnnContent = new();

    public FrmCoachingAndAnnouncements(IPlannerService planner, IStudentService students, UserSession session)
    {
        _planner = planner;
        _students = students;
        _session = session;
        Text = "Koçluk ve Duyurular";

        var split = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = true,
            SplitterPosition = 580
        };

        BuildCoachingPanel(split.Panel1);
        BuildAnnouncementPanel(split.Panel2);

        Controls.Add(split);
        Load += (_, _) =>
        {
            LoadNotes();
            LoadAnnouncements();
        };
    }

    private void BuildCoachingPanel(Control host)
    {
        var header = new PanelControl { Dock = DockStyle.Top, Height = _session.IsStudent ? 42 : 132 };
        var lblHeader = new LabelControl { Text = "💬 Koçluk Görüşme Notları", Location = new Point(12, 12) };
        lblHeader.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        lblHeader.Appearance.ForeColor = UiTheme.NavyDark;
        header.Controls.Add(lblHeader);

        if (!_session.IsStudent)
        {
            var lblSt = new LabelControl { Text = "Öğrenci:", Location = new Point(12, 44) };
            _cmbStudent.SetBounds(75, 40, 220, 26);
            _cmbStudent.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            var stList = _students.GetStudents(_session);
            foreach (var s in stList)
                _cmbStudent.Properties.Items.Add(new StudentChoice(s.StudentProfileId, s.FullName));
            if (_cmbStudent.Properties.Items.Count > 0) _cmbStudent.SelectedIndex = 0;

            var lblSum = new LabelControl { Text = "Görüşme Özeti:", Location = new Point(12, 74) };
            _txtSummary.SetBounds(115, 70, 440, 24);
            UiTheme.StyleInput(_txtSummary, UiTheme.BorderSoft, Color.White);

            var lblGoal = new LabelControl { Text = "Sonraki Hedef:", Location = new Point(12, 102) };
            _txtNextGoal.SetBounds(115, 98, 320, 24);
            UiTheme.StyleInput(_txtNextGoal, UiTheme.BorderSoft, Color.White);

            var btnAddNote = new SimpleButton { Text = "+ Not Ekle" };
            btnAddNote.SetBounds(445, 96, 110, 28);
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
        _viewNotes.OptionsView.ColumnAutoWidth = true;

        var colDate = _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.MeetingDate), "Tarih");
        colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy";
        colDate.OptionsColumn.FixedWidth = true;
        colDate.Width = 95;

        if (!_session.IsStudent)
        {
            var colSt = _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.StudentName), "Öğrenci");
            colSt.OptionsColumn.FixedWidth = true;
            colSt.Width = 120;
        }

        var memoNotes = new RepositoryItemMemoEdit { WordWrap = true, ScrollBars = ScrollBars.None };
        _gridNotes.RepositoryItems.Add(memoNotes);

        var colSummary = _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.Summary), "Görüşme Özeti");
        colSummary.ColumnEdit = memoNotes;
        colSummary.Width = 240;

        var colGoal = _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.NextGoal), "Sonraki Hedef");
        colGoal.ColumnEdit = memoNotes;
        colGoal.Width = 160;

        host.Controls.Add(_gridNotes);
        host.Controls.Add(header);
    }

    private void BuildAnnouncementPanel(Control host)
    {
        bool canPublish = _session.IsAdmin || _session.IsCoach;
        var header = new PanelControl { Dock = DockStyle.Top, Height = canPublish ? 168 : 42 };

        var lblHeader = new LabelControl { Text = "📢 Sistem Duyuruları", Location = new Point(12, 12) };
        lblHeader.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        lblHeader.Appearance.ForeColor = UiTheme.NavyDark;
        header.Controls.Add(lblHeader);

        if (canPublish)
        {
            var lblAud = new LabelControl { Text = "Kime Hitaben:", Location = new Point(12, 44) };
            _cmbAudience.SetBounds(105, 40, 175, 26);
            _cmbAudience.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbAudience.Properties.Items.AddRange(new object[] { "Herkes", "Sadece Öğrenciler", "Sadece Koçlar" });
            _cmbAudience.SelectedIndex = 0;

            var lblTitle = new LabelControl { Text = "Başlık:", Location = new Point(292, 44) };
            _txtAnnTitle.SetBounds(342, 40, 230, 26);
            UiTheme.StyleInput(_txtAnnTitle, UiTheme.BorderSoft, Color.White);

            var lblBody = new LabelControl { Text = "Duyuru İçeriği:", Location = new Point(12, 76) };
            _txtAnnContent.SetBounds(105, 74, 467, 52);
            _txtAnnContent.Properties.ScrollBars = ScrollBars.Vertical;

            var btnPublish = new SimpleButton { Text = "📢 Duyuru Yayınla" };
            btnPublish.SetBounds(422, 132, 150, 28);
            UiTheme.StyleFlatButton(btnPublish, UiTheme.OrangeAccent, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
            btnPublish.Click += (_, _) => PublishAnnouncement();

            header.Controls.AddRange(new Control[]
            {
                lblAud, _cmbAudience, lblTitle, _txtAnnTitle, lblBody, _txtAnnContent, btnPublish
            });
        }

        _gridAnn.Dock = DockStyle.Fill;
        _gridAnn.MainView = _viewAnn;
        _gridAnn.ViewCollection.Add(_viewAnn);
        _viewAnn.GridControl = _gridAnn;
        _viewAnn.OptionsBehavior.Editable = false;
        _viewAnn.OptionsView.ShowGroupPanel = false;
        _viewAnn.OptionsView.RowAutoHeight = true;
        _viewAnn.OptionsView.ColumnAutoWidth = true;

        var colDate = _viewAnn.Columns.AddVisible(nameof(AnnouncementDisplayRow.CreatedAt), "Tarih");
        colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy";
        colDate.OptionsColumn.FixedWidth = true;
        colDate.Width = 92;

        var colAud = _viewAnn.Columns.AddVisible(nameof(AnnouncementDisplayRow.Audience), "Hedef Kitle");
        colAud.OptionsColumn.FixedWidth = true;
        colAud.Width = 122;

        var memoAnn = new RepositoryItemMemoEdit { WordWrap = true, ScrollBars = ScrollBars.None };
        _gridAnn.RepositoryItems.Add(memoAnn);

        var colTitle = _viewAnn.Columns.AddVisible(nameof(AnnouncementDisplayRow.Title), "Başlık");
        colTitle.ColumnEdit = memoAnn;
        colTitle.Width = 140;

        var colContent = _viewAnn.Columns.AddVisible(nameof(AnnouncementDisplayRow.Content), "İçerik (Tam Metin)");
        colContent.ColumnEdit = memoAnn;
        colContent.Width = 320;

        host.Controls.Add(_gridAnn);
        host.Controls.Add(header);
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

    private void PublishAnnouncement()
    {
        string audience = _cmbAudience.Text;
        string rawTitle = (_txtAnnTitle.Text ?? string.Empty).Trim();
        if (rawTitle.Length < 2)
        {
            XtraMessageBox.Show("Lütfen duyuru başlığı girin.");
            return;
        }

        // Hedef kitle etiketini baslik onekiyle saklayarak mevcut veritabani semasini bozmadan tutuyoruz
        string taggedTitle = $"[{audience}] {rawTitle}";
        var res = _planner.AddAnnouncement(_session, taggedTitle, _txtAnnContent.Text);
        if (!res.Success)
        {
            XtraMessageBox.Show(res.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _txtAnnTitle.Text = _txtAnnContent.Text = string.Empty;
        LoadAnnouncements();
    }

    private void LoadAnnouncements()
    {
        var raw = _planner.GetAnnouncements();
        var list = new List<AnnouncementDisplayRow>();

        foreach (var a in raw)
        {
            string audience = "Herkes";
            string cleanTitle = a.Title ?? string.Empty;

            if (cleanTitle.StartsWith("[") && cleanTitle.Contains("] "))
            {
                int end = cleanTitle.IndexOf("] ", StringComparison.Ordinal);
                audience = cleanTitle.Substring(1, end - 1);
                cleanTitle = cleanTitle.Substring(end + 2);
            }

            // Rol bazli gorunurluk filtresi
            if (_session.IsStudent && audience == "Sadece Koçlar") continue;
            if (_session.IsCoach && audience == "Sadece Öğrenciler") continue;

            list.Add(new AnnouncementDisplayRow(a.Id, a.CreatedAt, audience, cleanTitle, a.Content));
        }

        _gridAnn.DataSource = list;
        _viewAnn.LayoutChanged();
    }

    private sealed record StudentChoice(int ProfileId, string FullName)
    {
        public override string ToString() => FullName;
    }
}
