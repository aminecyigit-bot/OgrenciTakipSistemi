using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

// Koçluk Görüşmeleri ve Duyurular Ekranı
public class FrmCoachingAndAnnouncements : XtraForm
{
    private readonly IPlannerService _planner;
    private readonly IStudentService _students;
    private readonly UserSession _session;

    private readonly ComboBoxEdit _cmbStudent = new();
    private readonly TextEdit _txtSummary = new();
    private readonly TextEdit _txtGoal = new();
    private readonly GridControl _gridNotes = new();
    private readonly GridView _viewNotes = new();

    private readonly TextEdit _txtAnnTitle = new();
    private readonly TextEdit _txtAnnBody = new();
    private readonly GridControl _gridAnn = new();
    private readonly GridView _viewAnn = new();

    public FrmCoachingAndAnnouncements(IPlannerService planner, IStudentService students, UserSession session)
    {
        _planner = planner;
        _students = students;
        _session = session;

        Text = "Koçluk Görüşmeleri ve Duyurular";
        ClientSize = new Size(1020, 640);

        // Üst yarı: Koçluk Görüşmeleri
        var pnlTop = new PanelControl { Dock = DockStyle.Top, Height = 320 };
        var lblCoachHead = new LabelControl { Text = "Koçluk Görüşme Notları ve Hedefler", Location = new Point(14, 10) };
        lblCoachHead.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        pnlTop.Controls.Add(lblCoachHead);

        int gridY = 38;
        if (!session.IsStudent)
        {
            _cmbStudent.SetBounds(14, 36, 190, 24);
            _cmbStudent.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            foreach (var s in _students.GetStudents(session))
                _cmbStudent.Properties.Items.Add(new StudentChoice(s.StudentProfileId, $"{s.FullName} ({s.StudentNumber})"));
            if (_cmbStudent.Properties.Items.Count > 0) _cmbStudent.SelectedIndex = 0;

            _txtSummary.SetBounds(212, 36, 330, 24);
            _txtSummary.Properties.NullValuePrompt = "Görüşme özeti...";

            _txtGoal.SetBounds(550, 36, 260, 24);
            _txtGoal.Properties.NullValuePrompt = "Sonraki hafta hedefi...";

            var btnSaveNote = new SimpleButton { Text = "Görüşme Kaydet" };
            btnSaveNote.SetBounds(820, 34, 150, 28);
            btnSaveNote.Appearance.BackColor = Color.FromArgb(242, 105, 70);
            btnSaveNote.Appearance.ForeColor = Color.White;
            btnSaveNote.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnSaveNote.Click += (s, e) => SaveNote();

            pnlTop.Controls.AddRange(new Control[] { _cmbStudent, _txtSummary, _txtGoal, btnSaveNote });
            gridY = 72;
        }

        _gridNotes.SetBounds(14, gridY, 980, 310 - gridY);
        _gridNotes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _gridNotes.MainView = _viewNotes;
        _gridNotes.ViewCollection.Add(_viewNotes);
        _viewNotes.GridControl = _gridNotes;
        _viewNotes.OptionsBehavior.Editable = false;
        _viewNotes.OptionsView.ShowGroupPanel = false;
        _viewNotes.OptionsView.ColumnAutoWidth = true;
        var colMDate = _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.MeetingDate), "Tarih");
        colMDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colMDate.DisplayFormat.FormatString = "dd.MM.yyyy";
        _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.CoachName), "Koç");
        _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.StudentName), "Öğrenci");
        _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.Summary), "Görüşme Özeti");
        _viewNotes.Columns.AddVisible(nameof(CoachingNoteItem.NextGoal), "Sonraki Hedef");
        pnlTop.Controls.Add(_gridNotes);

        // Alt yarı: Duyurular
        var pnlBottom = new PanelControl { Dock = DockStyle.Fill };
        var lblAnnHead = new LabelControl { Text = "Sistem Duyuruları", Location = new Point(14, 10) };
        lblAnnHead.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        pnlBottom.Controls.Add(lblAnnHead);

        int annY = 38;
        if (!session.IsStudent)
        {
            _txtAnnTitle.SetBounds(14, 36, 240, 24);
            _txtAnnTitle.Properties.NullValuePrompt = "Duyuru başlığı...";

            _txtAnnBody.SetBounds(262, 36, 548, 24);
            _txtAnnBody.Properties.NullValuePrompt = "Duyuru içeriği...";

            var btnAnn = new SimpleButton { Text = "Duyuru Yayınla" };
            btnAnn.SetBounds(820, 34, 150, 28);
            btnAnn.Appearance.BackColor = Color.FromArgb(62, 70, 160);
            btnAnn.Appearance.ForeColor = Color.White;
            btnAnn.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnAnn.Click += (s, e) => PublishAnnouncement();

            pnlBottom.Controls.AddRange(new Control[] { _txtAnnTitle, _txtAnnBody, btnAnn });
            annY = 72;
        }

        _gridAnn.SetBounds(14, annY, 980, 230);
        _gridAnn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _gridAnn.MainView = _viewAnn;
        _gridAnn.ViewCollection.Add(_viewAnn);
        _viewAnn.GridControl = _gridAnn;
        _viewAnn.OptionsBehavior.Editable = false;
        _viewAnn.OptionsView.ShowGroupPanel = false;
        _viewAnn.OptionsView.ColumnAutoWidth = true;
        var colADate = _viewAnn.Columns.AddVisible(nameof(AnnouncementItem.CreatedAt), "Tarih");
        colADate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colADate.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        _viewAnn.Columns.AddVisible(nameof(AnnouncementItem.AuthorName), "Yayınlayan");
        _viewAnn.Columns.AddVisible(nameof(AnnouncementItem.Title), "Başlık");
        _viewAnn.Columns.AddVisible(nameof(AnnouncementItem.Content), "İçerik");
        pnlBottom.Controls.Add(_gridAnn);

        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
        Load += (s, e) => LoadAll();
    }

    private void LoadAll()
    {
        _gridNotes.DataSource = _planner.GetCoachingNotes(_session).ToList();
        _gridAnn.DataSource = _planner.GetAnnouncements().ToList();
    }

    private void SaveNote()
    {
        if (_cmbStudent.SelectedItem is not StudentChoice st)
        {
            XtraMessageBox.Show("Öğrenci seçin.");
            return;
        }
        var res = _planner.AddCoachingNote(_session, st.ProfileId, DateTime.Today, _txtSummary.Text, _txtGoal.Text);
        if (!res.Success)
        {
            XtraMessageBox.Show(res.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _txtSummary.Text = string.Empty;
        _txtGoal.Text = string.Empty;
        LoadAll();
    }

    private void PublishAnnouncement()
    {
        var res = _planner.AddAnnouncement(_session, _txtAnnTitle.Text, _txtAnnBody.Text);
        if (!res.Success)
        {
            XtraMessageBox.Show(res.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _txtAnnTitle.Text = string.Empty;
        _txtAnnBody.Text = string.Empty;
        LoadAll();
    }

    private sealed record StudentChoice(int ProfileId, string Label)
    {
        public override string ToString() => Label;
    }
}
