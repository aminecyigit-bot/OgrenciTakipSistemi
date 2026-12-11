using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

// Videodaki "Programım" (Görevler ve Ödevler) Ekranı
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
        ClientSize = new Size(1000, 620);

        var pnlTop = new PanelControl { Dock = DockStyle.Top, Height = 105 };
        int x = 16;

        if (!session.IsStudent)
        {
            var lblSt = new LabelControl { Text = "Öğrenci Seç", Location = new Point(x, 12) };
            _cmbStudent.SetBounds(x, 32, 190, 24);
            _cmbStudent.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            var list = _students.GetStudents(session);
            foreach (var s in list)
                _cmbStudent.Properties.Items.Add(new StudentChoice(s.StudentProfileId, $"{s.FullName} ({s.StudentNumber})"));
            if (_cmbStudent.Properties.Items.Count > 0) _cmbStudent.SelectedIndex = 0;
            pnlTop.Controls.AddRange(new Control[] { lblSt, _cmbStudent });
            x += 200;
        }

        var lblCourse = new LabelControl { Text = "Ders", Location = new Point(x, 12) };
        _cmbCourse.SetBounds(x, 32, 130, 24);
        _cmbCourse.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbCourse.Properties.Items.Add("Genel");
        foreach (var c in _catalog.GetCourses())
            _cmbCourse.Properties.Items.Add(c.Name);
        _cmbCourse.SelectedIndex = 0;
        x += 140;

        var lblTitle = new LabelControl { Text = "Görev / Ödev Açıklaması", Location = new Point(x, 12) };
        _txtTitle.SetBounds(x, 32, session.IsStudent ? 360 : 250, 24);
        x += (session.IsStudent ? 370 : 260);

        var lblDate = new LabelControl { Text = "Hedef Tarih", Location = new Point(x, 12) };
        _dtDue.SetBounds(x, 32, 110, 24);
        _dtDue.DateTime = DateTime.Today;
        x += 120;

        var lblMin = new LabelControl { Text = "Süre (dk)", Location = new Point(x, 12) };
        _spnMin.SetBounds(x, 32, 75, 24);
        _spnMin.Properties.IsFloatValue = false;
        _spnMin.Properties.MinValue = 5;
        _spnMin.Properties.MaxValue = 600;
        _spnMin.Value = 45;
        x += 88;

        var btnAdd = new SimpleButton { Text = session.IsStudent ? "+ Görev Ekle" : "+ Ödev Ata" };
        btnAdd.SetBounds(x, 26, 130, 34);
        btnAdd.Appearance.BackColor = Color.FromArgb(249, 115, 22);
        btnAdd.Appearance.ForeColor = Color.White;
        btnAdd.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnAdd.Click += (s, e) => AddTask();

        var lblHint = new LabelControl
        {
            Text = "İpucu: Bir görevi tamamladığınızda tablodaki 'Tamamlandı' kutucuğuna tıklayabilirsiniz.",
            Location = new Point(16, 72)
        };
        lblHint.Appearance.ForeColor = Color.DimGray;

        pnlTop.Controls.AddRange(new Control[]
        {
            lblCourse, _cmbCourse, lblTitle, _txtTitle, lblDate, _dtDue, lblMin, _spnMin, btnAdd, lblHint
        });

        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ColumnAutoWidth = true;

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
        chk.EditValueChanged += (s, e) => _view.PostEditor();
        _grid.RepositoryItems.Add(chk);
        colDone.ColumnEdit = chk;
        _view.CellValueChanged += (s, e) =>
        {
            if (e.Column.FieldName != nameof(TaskItem.IsCompleted)) return;
            if (_view.GetRow(e.RowHandle) is not TaskItem item) return;
            _planner.ToggleTask(_session, item.Id, item.IsCompleted);
            BeginInvoke(new Action(LoadData));
        };

        Controls.Add(_grid);
        Controls.Add(pnlTop);
        Load += (s, e) => LoadData();
    }

    private void LoadData()
    {
        _grid.DataSource = _planner.GetTasks(_session).ToList();
    }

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

    private sealed record StudentChoice(int ProfileId, string Label)
    {
        public override string ToString() => Label;
    }
}
