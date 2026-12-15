using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmStudents : XtraForm
{
    private readonly IStudentService _students;
    private readonly UserSession _session;
    private readonly GridControl _gridStudents = new();
    private readonly GridView _viewStudents = new();
    private readonly GridControl _gridLogs = new();
    private readonly GridView _viewLogs = new();
    private readonly LabelControl _lblLogs = new();
    private List<StudyLogItem> _currentLogs = new();

    public FrmStudents(IStudentService students, UserSession session)
    {
        _students = students;
        _session = session;

        Text = session.IsAdmin ? "Öğrenciler" : "Öğrencilerim";
        BackColor = UiTheme.PageBg;

        var topBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = UiTheme.PageBg };

        if (session.IsAdmin)
        {
            var btnAssign = new SimpleButton { Text = "+ Koç Ata" };
            btnAssign.SetBounds(4, 8, 122, 34);
            btnAssign.Cursor = Cursors.Hand;
            UiTheme.StyleFlatButton(btnAssign, UiTheme.NavySoft, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
            btnAssign.Click += (_, _) => AssignCoach();

            var btnUnassign = new SimpleButton { Text = "Koç Atamasını Kaldır" };
            btnUnassign.SetBounds(136, 8, 176, 34);
            btnUnassign.Cursor = Cursors.Hand;
            UiTheme.StyleFlatButton(btnUnassign, UiTheme.OrangeAccent, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
            btnUnassign.Click += (_, _) => UnassignCoach();

            var lblHint = new LabelControl
            {
                Text = "Satır sonundaki (i) simgesine tıklayarak öğrenci kartını açabilirsiniz.",
                Location = new Point(326, 16)
            };
            lblHint.Appearance.ForeColor = UiTheme.TextMuted;

            topBar.Controls.AddRange(new Control[] { btnAssign, btnUnassign, lblHint });
        }
        else
        {
            var lblInfo = new LabelControl
            {
                Text = "Size atanmış öğrenciler listelenir. Detay kartı için satır sonundaki (i) simgesine tıklayın.",
                Location = new Point(6, 16)
            };
            lblInfo.Appearance.ForeColor = UiTheme.TextMuted;
            topBar.Controls.Add(lblInfo);
        }

        var btnRefresh = new CircularRefreshButton
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(topBar.Width - 40, 9)
        };
        btnRefresh.Click += (_, _) => LoadStudents();
        topBar.Controls.Add(btnRefresh);

        var pnlUpper = new Panel { Dock = DockStyle.Top, Height = 285, Padding = new Padding(4, 2, 4, 8), BackColor = UiTheme.PageBg };
        _gridStudents.Dock = DockStyle.Fill;
        _gridStudents.MainView = _viewStudents;
        _gridStudents.ViewCollection.Add(_viewStudents);
        _viewStudents.GridControl = _gridStudents;
        _viewStudents.OptionsBehavior.Editable = false;
        _viewStudents.OptionsView.ShowGroupPanel = false;

        _viewStudents.Columns.AddVisible(nameof(StudentListItem.FullName), "Ad Soyad");
        _viewStudents.Columns.AddVisible(nameof(StudentListItem.StudentNumber), "Öğrenci No");
        _viewStudents.Columns.AddVisible(nameof(StudentListItem.Email), "E-posta");
        _viewStudents.Columns.AddVisible(nameof(StudentListItem.Coaches), "Koç(lar)");
        _viewStudents.Columns.AddVisible(nameof(StudentListItem.TotalMinutes), "Süre (dk)");
        _viewStudents.Columns.AddVisible(nameof(StudentListItem.TotalQuestions), "Soru");
        var colLast = _viewStudents.Columns.AddVisible(nameof(StudentListItem.LastStudyDate), "Son Çalışma");
        colLast.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colLast.DisplayFormat.FormatString = "dd.MM.yyyy";
        _viewStudents.Columns.AddVisible(nameof(StudentListItem.IsActive), "Aktif");

        UiTheme.AttachCircularInfoColumn(_gridStudents, _viewStudents, OpenStudentDetail);

        _viewStudents.FocusedRowChanged += (_, _) => LoadLogs();
        _viewStudents.DoubleClick += (_, _) =>
        {
            var hit = _viewStudents.CalcHitInfo(_gridStudents.PointToClient(Control.MousePosition));
            if (hit.InRow || hit.InRowCell) OpenStudentDetail();
        };
        pnlUpper.Controls.Add(_gridStudents);

        var pnlMid = new Panel { Dock = DockStyle.Top, Height = 34, Padding = new Padding(4, 6, 4, 4), BackColor = UiTheme.PageBg };
        _lblLogs.Dock = DockStyle.Fill;
        _lblLogs.Text = "Bir öğrenci seçin.";
        _lblLogs.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        _lblLogs.Appearance.ForeColor = UiTheme.NavyDark;
        pnlMid.Controls.Add(_lblLogs);

        var pnlLower = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4, 2, 4, 4), BackColor = UiTheme.PageBg };
        _gridLogs.Dock = DockStyle.Fill;
        _gridLogs.MainView = _viewLogs;
        _gridLogs.ViewCollection.Add(_viewLogs);
        _viewLogs.GridControl = _gridLogs;
        _viewLogs.OptionsBehavior.Editable = false;
        _viewLogs.OptionsView.ShowGroupPanel = false;

        var colDate = _viewLogs.Columns.AddVisible(nameof(StudyLogItem.StudyDate), "Tarih");
        colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy";
        _viewLogs.Columns.AddVisible(nameof(StudyLogItem.Course), "Ders");
        _viewLogs.Columns.AddVisible(nameof(StudyLogItem.Topic), "Konu");
        _viewLogs.Columns.AddVisible(nameof(StudyLogItem.Minutes), "Süre (dk)");
        _viewLogs.Columns.AddVisible(nameof(StudyLogItem.QuestionsSolved), "Soru");
        _viewLogs.Columns.AddVisible(nameof(StudyLogItem.Note), "Not");
        pnlLower.Controls.Add(_gridLogs);

        Controls.Add(pnlLower);
        Controls.Add(pnlMid);
        Controls.Add(pnlUpper);
        Controls.Add(topBar);

        Load += (_, _) => LoadStudents();
    }

    private void LoadStudents()
    {
        int? keepId = (_viewStudents.GetFocusedRow() as StudentListItem)?.StudentProfileId;
        var list = _students.GetStudents(_session).ToList();
        _gridStudents.DataSource = list;

        int index = keepId is null ? 0 : list.FindIndex(x => x.StudentProfileId == keepId);
        if (index >= 0) _viewStudents.FocusedRowHandle = index;
        LoadLogs();
    }

    private void LoadLogs()
    {
        if (_viewStudents.GetFocusedRow() is StudentListItem student)
        {
            _lblLogs.Text = $"📘 {student.FullName} — Çalışma Kayıtları";
            _currentLogs = _students.GetStudentLogs(_session, student.StudentProfileId).ToList();
            _gridLogs.DataSource = _currentLogs;
        }
        else
        {
            _lblLogs.Text = "Bir öğrenci seçin.";
            _currentLogs = new List<StudyLogItem>();
            _gridLogs.DataSource = _currentLogs;
        }
    }

    private void OpenStudentDetail()
    {
        if (_viewStudents.GetFocusedRow() is not StudentListItem student) return;
        using var dialog = FrmUserDetail.ForStudent(student, _currentLogs.Count);
        dialog.ShowDialog(this);
    }

    private void AssignCoach()
    {
        if (_viewStudents.GetFocusedRow() is not StudentListItem student)
        {
            XtraMessageBox.Show("Önce listeden bir öğrenci seçin.");
            return;
        }
        var coaches = _students.GetCoaches(_session, onlyActive: true);
        if (coaches.Count == 0)
        {
            XtraMessageBox.Show("Aktif koç yok. Önce Kullanıcı Yönetimi'nden bir koç ekleyin.");
            return;
        }
        using var pick = new FrmPickCoach("Koç Ata", student.FullName + " için koç seçin:", coaches);
        if (pick.ShowDialog(this) != DialogResult.OK || pick.SelectedCoach is null) return;
        ShowIfFailed(_students.AssignCoach(_session, student.StudentProfileId, pick.SelectedCoach.UserId));
        LoadStudents();
    }

    private void UnassignCoach()
    {
        if (_viewStudents.GetFocusedRow() is not StudentListItem student)
        {
            XtraMessageBox.Show("Önce listeden bir öğrenci seçin.");
            return;
        }
        var coaches = _students.GetCoaches(_session, assignedToStudentProfileId: student.StudentProfileId);
        if (coaches.Count == 0)
        {
            XtraMessageBox.Show("Bu öğrenciye atanmış koç yok.");
            return;
        }
        using var pick = new FrmPickCoach("Atamayı Kaldır", student.FullName + " için kaldırılacak koçu seçin:", coaches);
        if (pick.ShowDialog(this) != DialogResult.OK || pick.SelectedCoach is null) return;
        ShowIfFailed(_students.UnassignCoach(_session, student.StudentProfileId, pick.SelectedCoach.UserId));
        LoadStudents();
    }

    private static void ShowIfFailed(OperationResult result)
    {
        if (!result.Success)
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
