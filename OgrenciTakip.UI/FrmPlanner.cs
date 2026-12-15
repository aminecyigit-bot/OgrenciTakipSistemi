using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmPlanner : XtraForm
{
    private readonly IPlannerService _planner;
    private readonly ICatalogService _catalog;
    private readonly IStudentService _students;
    private readonly UserSession _session;

    private readonly ComboBoxEdit _cmbStudent = new();
    private readonly ComboBoxEdit _cmbCourse = new();
    private readonly TextEdit _txtTitle = new();
    private readonly DateEdit _dtDue = new();
    private readonly SpinEdit _spnMin = new();
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();

    public FrmPlanner(IPlannerService planner, ICatalogService catalog, IStudentService students, UserSession session)
    {
        _planner = planner;
        _catalog = catalog;
        _students = students;
        _session = session;

        Text = session.IsStudent ? "Programım ve Görevlerim" : "Öğrenci Programı ve Ödev Atama";
        ClientSize = new Size(1060, 620);

        var pnlTop = new PanelControl { Dock = DockStyle.Top, Height = 105 };
        int x = 16;

        if (!session.IsStudent)
        {
            var lblSt = new LabelControl { Text = "Öğrenci Seç", Location = new Point(x, 12) };
            _cmbStudent.SetBounds(x, 32, 185, 24);
            _cmbStudent.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            var list = _students.GetStudents(session);
            foreach (var s in list)
                _cmbStudent.Properties.Items.Add(new StudentChoice(s.StudentProfileId, $"{s.FullName} ({s.StudentNumber})"));
            if (_cmbStudent.Properties.Items.Count > 0) _cmbStudent.SelectedIndex = 0;
            pnlTop.Controls.AddRange(new Control[] { lblSt, _cmbStudent });
            x += 195;
        }

        var lblCourse = new LabelControl { Text = "Ders", Location = new Point(x, 12) };
        _cmbCourse.SetBounds(x, 32, 125, 24);
        _cmbCourse.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbCourse.Properties.Items.Add("Genel");
        foreach (var c in _catalog.GetCourses())
            _cmbCourse.Properties.Items.Add(c.Name);
        _cmbCourse.SelectedIndex = 0;
        x += 135;

        var lblTitle = new LabelControl { Text = "Görev / Ödev Açıklaması", Location = new Point(x, 12) };
        _txtTitle.SetBounds(x, 32, session.IsStudent ? 360 : 225, 24);
        x += (session.IsStudent ? 370 : 235);

        var lblDate = new LabelControl { Text = "Hedef Tarih", Location = new Point(x, 12) };
        _dtDue.SetBounds(x, 32, 108, 24);
        _dtDue.DateTime = DateTime.Today;
        x += 116;

        var lblMin = new LabelControl { Text = "Süre (dk)", Location = new Point(x, 12) };
        _spnMin.SetBounds(x, 32, 70, 24);
        _spnMin.Properties.IsFloatValue = false;
        _spnMin.Properties.MinValue = 5;
        _spnMin.Properties.MaxValue = 600;
        _spnMin.Value = 45;
        x += 80;

        var btnAdd = new SimpleButton { Text = session.IsStudent ? "+ Görev Ekle" : "+ Ödev Ata" };
        btnAdd.SetBounds(x, 26, 124, 34);
        btnAdd.Cursor = Cursors.Hand;
        UiTheme.StyleFlatButton(btnAdd, UiTheme.OrangeAccent, Color.White, new Font("Segoe UI", 9.5f, FontStyle.Bold));
        btnAdd.Click += (_, _) => AddTask();
        x += 132;

        if (!session.IsStudent)
        {
            var btnDelete = new SimpleButton { Text = "🗑️ Görevi Sil" };
            btnDelete.SetBounds(x, 26, 122, 34);
            btnDelete.Cursor = Cursors.Hand;
            UiTheme.StyleFlatButton(btnDelete, UiTheme.LogoutRed, Color.White, new Font("Segoe UI", 9.5f, FontStyle.Bold));
            btnDelete.Click += (_, _) => DeleteSelectedTask();
            pnlTop.Controls.Add(btnDelete);
        }

        var lblHint = new LabelControl
        {
            Text = session.IsStudent
                ? "İpucu: Bir görevi tamamladığınızda tablodaki 'Tamamlandı' kutucuğuna tıklayabilirsiniz."
                : "İpucu: Atanan bir görevi kaldırmak için satır sonundaki (×) simgesine veya 'Görevi Sil' butonuna basabilirsiniz.",
            Location = new Point(16, 72)
        };
        lblHint.Appearance.ForeColor = UiTheme.TextMuted;

        pnlTop.Controls.AddRange(new Control[]
        {
            lblCourse, _cmbCourse, lblTitle, _txtTitle, lblDate, _dtDue, lblMin, _spnMin, btnAdd, lblHint
        });

        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _view.OptionsView.ShowGroupPanel = false;

        if (!session.IsStudent)
            _view.Columns.AddVisible(nameof(TaskItem.StudentName), "Öğrenci");

        var colDone = _view.Columns.AddVisible(nameof(TaskItem.IsCompleted), "Tamamlandı");
        var colDate = _view.Columns.AddVisible(nameof(TaskItem.DueDate), "Tarih");
        colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy";
        _view.Columns.AddVisible(nameof(TaskItem.CourseName), "Ders");
        _view.Columns.AddVisible(nameof(TaskItem.Title), "Görev / Ödev");
        _view.Columns.AddVisible(nameof(TaskItem.TargetMinutes), "Hedef (dk)");
        _view.Columns.AddVisible(nameof(TaskItem.Source), "Kaynak");

        foreach (GridColumn col in _view.Columns)
            col.OptionsColumn.AllowEdit = false;
        colDone.OptionsColumn.AllowEdit = true;

        var chk = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
        chk.EditValueChanged += (_, _) => _view.PostEditor();
        _grid.RepositoryItems.Add(chk);
        colDone.ColumnEdit = chk;
        _view.CellValueChanged += (_, e) =>
        {
            if (e.Column.FieldName != nameof(TaskItem.IsCompleted)) return;
            if (_view.GetRow(e.RowHandle) is not TaskItem item) return;
            _planner.ToggleTask(_session, item.Id, item.IsCompleted);
            BeginInvoke(new Action(LoadData));
        };

        if (!session.IsStudent)
            UiTheme.AttachCircularDeleteColumn(_grid, _view, DeleteSelectedTask);

        Controls.Add(_grid);
        Controls.Add(pnlTop);
        Load += (_, _) => LoadData();
    }

    private void LoadData() => _grid.DataSource = _planner.GetTasks(_session).ToList();

    private void AddTask()
    {
        int? targetId = (_cmbStudent.SelectedItem as StudentChoice)?.ProfileId;
        var res = _planner.AddTask(_session, targetId, _txtTitle.Text, _cmbCourse.Text, _dtDue.DateTime, (int)_spnMin.Value);
        if (!res.Success)
        {
            XtraMessageBox.Show(res.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _txtTitle.Text = string.Empty;
        LoadData();
    }

    private void DeleteSelectedTask()
    {
        if (_view.GetFocusedRow() is not TaskItem item)
        {
            XtraMessageBox.Show("Önce listeden silinecek bir görev seçin.");
            return;
        }

        if (XtraMessageBox.Show($"'{item.Title}' görevini silmek istediğinize emin misiniz?", "Görevi Sil",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            var res = _planner.DeleteTask(_session, item.Id);
            if (!res.Success)
                XtraMessageBox.Show(res.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                LoadData();
        }
        catch (UnauthorizedAccessException ex)
        {
            XtraMessageBox.Show(ex.Message, "Yetki", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private sealed record StudentChoice(int ProfileId, string Label)
    {
        public override string ToString() => Label;
    }
}
