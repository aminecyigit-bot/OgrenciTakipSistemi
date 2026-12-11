using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

// Yönetici: tüm öğrenciler ve koç atama. Koç: yalnızca kendisine atanmış öğrenciler.
public class FrmStudents : XtraForm
{
    private readonly IStudentService _students;
    private readonly UserSession _session;
    private readonly GridControl _gridStudents = new();
    private readonly GridView _viewStudents = new();
    private readonly GridControl _gridLogs = new();
    private readonly GridView _viewLogs = new();
    private readonly LabelControl _lblLogs = new();

    public FrmStudents(IStudentService students, UserSession session)
    {
        _students = students;
        _session = session;

        Text = session.IsAdmin ? "Öğrenciler" : "Öğrencilerim";
        ClientSize = new Size(980, 640);
        StartPosition = FormStartPosition.CenterParent;

        var btnRefresh = new SimpleButton { Text = "Yenile" };
        btnRefresh.SetBounds(10, 10, 100, 32);
        btnRefresh.Click += (s, e) => LoadStudents();
        Controls.Add(btnRefresh);

        if (session.IsAdmin)
        {
            var btnAssign = new SimpleButton { Text = "Koç Ata" };
            btnAssign.SetBounds(120, 10, 130, 32);
            btnAssign.Click += (s, e) => AssignCoach();

            var btnUnassign = new SimpleButton { Text = "Koç Atamasını Kaldır" };
            btnUnassign.SetBounds(260, 10, 190, 32);
            btnUnassign.Click += (s, e) => UnassignCoach();

            Controls.AddRange(new Control[] { btnAssign, btnUnassign });
        }
        else
        {
            Controls.Add(new LabelControl
            {
                Text = "Yalnızca size atanmış öğrenciler listelenir.",
                Location = new Point(130, 18)
            });
        }

        _gridStudents.MainView = _viewStudents;
        _gridStudents.ViewCollection.Add(_viewStudents);
        _viewStudents.GridControl = _gridStudents;
        _gridStudents.SetBounds(10, 52, 960, 270);
        _gridStudents.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _viewStudents.OptionsBehavior.Editable = false;
        _viewStudents.OptionsView.ShowGroupPanel = false;
        _viewStudents.OptionsView.ColumnAutoWidth = true;
        _viewStudents.Columns.AddVisible(nameof(StudentListItem.FullName), "Ad Soyad");
        _viewStudents.Columns.AddVisible(nameof(StudentListItem.StudentNumber), "Öğrenci No");
        _viewStudents.Columns.AddVisible(nameof(StudentListItem.Email), "E-posta");
        _viewStudents.Columns.AddVisible(nameof(StudentListItem.Coaches), "Koç(lar)");
        _viewStudents.Columns.AddVisible(nameof(StudentListItem.TotalMinutes), "Toplam Süre (dk)");
        _viewStudents.Columns.AddVisible(nameof(StudentListItem.TotalQuestions), "Toplam Soru");
        var colLast = _viewStudents.Columns.AddVisible(nameof(StudentListItem.LastStudyDate), "Son Çalışma");
        colLast.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colLast.DisplayFormat.FormatString = "dd.MM.yyyy";
        _viewStudents.Columns.AddVisible(nameof(StudentListItem.IsActive), "Aktif");
        _viewStudents.FocusedRowChanged += (s, e) => LoadLogs();

        _lblLogs.Location = new Point(10, 332);
        _lblLogs.Text = "Bir öğrenci seçin.";
        _lblLogs.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        _gridLogs.MainView = _viewLogs;
        _gridLogs.ViewCollection.Add(_viewLogs);
        _viewLogs.GridControl = _gridLogs;
        _gridLogs.SetBounds(10, 358, 960, 272);
        _gridLogs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _viewLogs.OptionsBehavior.Editable = false;
        _viewLogs.OptionsView.ShowGroupPanel = false;
        _viewLogs.OptionsView.ColumnAutoWidth = true;
        var colDate = _viewLogs.Columns.AddVisible(nameof(StudyLogItem.StudyDate), "Tarih");
        colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy";
        _viewLogs.Columns.AddVisible(nameof(StudyLogItem.Course), "Ders");
        _viewLogs.Columns.AddVisible(nameof(StudyLogItem.Topic), "Konu");
        _viewLogs.Columns.AddVisible(nameof(StudyLogItem.Minutes), "Süre (dk)");
        _viewLogs.Columns.AddVisible(nameof(StudyLogItem.QuestionsSolved), "Soru");
        _viewLogs.Columns.AddVisible(nameof(StudyLogItem.Note), "Not");

        Controls.AddRange(new Control[] { _gridStudents, _lblLogs, _gridLogs });
        Load += (s, e) => LoadStudents();
    }

    private void LoadStudents()
    {
        int? keepId = (_viewStudents.GetFocusedRow() as StudentListItem)?.StudentProfileId;

        var list = _students.GetStudents(_session).ToList();
        _gridStudents.DataSource = list;

        int index = keepId is null ? 0 : list.FindIndex(x => x.StudentProfileId == keepId);
        if (index >= 0)
            _viewStudents.FocusedRowHandle = index;

        LoadLogs();
    }

    private void LoadLogs()
    {
        if (_viewStudents.GetFocusedRow() is StudentListItem student)
        {
            _lblLogs.Text = student.FullName + " - çalışma kayıtları";
            _gridLogs.DataSource = _students.GetStudentLogs(_session, student.StudentProfileId).ToList();
        }
        else
        {
            _lblLogs.Text = "Bir öğrenci seçin.";
            _gridLogs.DataSource = new List<StudyLogItem>();
        }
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
        if (pick.ShowDialog(this) != DialogResult.OK || pick.SelectedCoach is null)
            return;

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
        if (pick.ShowDialog(this) != DialogResult.OK || pick.SelectedCoach is null)
            return;

        ShowIfFailed(_students.UnassignCoach(_session, student.StudentProfileId, pick.SelectedCoach.UserId));
        LoadStudents();
    }

    private static void ShowIfFailed(OperationResult result)
    {
        if (!result.Success)
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
