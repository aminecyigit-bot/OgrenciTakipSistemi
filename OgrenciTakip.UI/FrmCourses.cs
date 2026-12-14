using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmCourses : XtraForm
{
    private readonly ICatalogService _catalog;
    private readonly UserSession _session;
    private readonly GridControl _gridCourses = new();
    private readonly GridView _viewCourses = new();
    private readonly GridControl _gridTopics = new();
    private readonly GridView _viewTopics = new();
    private readonly TextEdit _txtCourse = new();
    private readonly TextEdit _txtTopic = new();

    public FrmCourses(ICatalogService catalog, UserSession session)
    {
        _catalog = catalog;
        _session = session;
        Text = "Dersler ve Konular";

        var split = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = true,
            SplitterPosition = 430
        };

        // Sol panel: Dersler
        var pnlLeftTop = new PanelControl { Dock = DockStyle.Top, Height = 92 };
        _txtCourse.SetBounds(12, 12, 260, 26);
        _txtCourse.Properties.NullValuePrompt = "Yeni ders adı...";
        UiTheme.StyleInput(_txtCourse, UiTheme.BorderSoft, Color.White);

        var btnAddCourse = new SimpleButton { Text = "+ Ekle" };
        btnAddCourse.SetBounds(280, 12, 120, 28);
        UiTheme.StyleFlatButton(btnAddCourse, UiTheme.NavySoft, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnAddCourse.Click += (_, _) =>
        {
            var res = _catalog.AddCourse(_session, _txtCourse.Text);
            ShowResult(res);
            if (res.Success) { _txtCourse.Text = string.Empty; LoadCourses(); }
        };

        var btnEditCourse = new SimpleButton { Text = "Adını Düzenle" };
        btnEditCourse.SetBounds(12, 48, 130, 30);
        UiTheme.StyleFlatButton(btnEditCourse, Color.FromArgb(70, 110, 235), Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnEditCourse.Click += (_, _) => EditSelectedCourse();

        var btnDelCourse = new SimpleButton { Text = "Dersi Sil" };
        btnDelCourse.SetBounds(150, 48, 110, 30);
        UiTheme.StyleFlatButton(btnDelCourse, UiTheme.LogoutRed, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnDelCourse.Click += (_, _) => DeleteSelectedCourse();

        pnlLeftTop.Controls.AddRange(new Control[] { _txtCourse, btnAddCourse, btnEditCourse, btnDelCourse });

        _gridCourses.Dock = DockStyle.Fill;
        _gridCourses.MainView = _viewCourses;
        _gridCourses.ViewCollection.Add(_viewCourses);
        _viewCourses.GridControl = _gridCourses;
        _viewCourses.OptionsBehavior.Editable = false;
        _viewCourses.OptionsView.ShowGroupPanel = false;
        _viewCourses.Columns.AddVisible(nameof(CourseListItem.Name), "Ders Adı");
        _viewCourses.Columns.AddVisible(nameof(CourseListItem.TopicCount), "Konu Sayısı");
        _viewCourses.FocusedRowChanged += (_, _) => LoadTopics();

        split.Panel1.Controls.Add(_gridCourses);
        split.Panel1.Controls.Add(pnlLeftTop);

        // Sağ panel: Seçili dersin konuları
        var pnlRightTop = new PanelControl { Dock = DockStyle.Top, Height = 92 };
        _txtTopic.SetBounds(12, 12, 310, 26);
        _txtTopic.Properties.NullValuePrompt = "Seçili derse yeni konu adı...";
        UiTheme.StyleInput(_txtTopic, UiTheme.BorderSoft, Color.White);

        var btnAddTopic = new SimpleButton { Text = "+ Konu Ekle" };
        btnAddTopic.SetBounds(330, 12, 130, 28);
        UiTheme.StyleFlatButton(btnAddTopic, UiTheme.OrangeAccent, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnAddTopic.Click += (_, _) =>
        {
            if (_viewCourses.GetFocusedRow() is not CourseListItem course)
            {
                XtraMessageBox.Show("Önce sol listeden bir ders seçin.");
                return;
            }
            var res = _catalog.AddTopic(_session, course.Id, _txtTopic.Text);
            ShowResult(res);
            if (res.Success) { _txtTopic.Text = string.Empty; LoadCourses(); }
        };

        var btnEditTopic = new SimpleButton { Text = "Konuyu Düzenle" };
        btnEditTopic.SetBounds(12, 48, 140, 30);
        UiTheme.StyleFlatButton(btnEditTopic, Color.FromArgb(70, 110, 235), Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnEditTopic.Click += (_, _) => EditSelectedTopic();

        var btnDelTopic = new SimpleButton { Text = "Konuyu Sil" };
        btnDelTopic.SetBounds(160, 48, 110, 30);
        UiTheme.StyleFlatButton(btnDelTopic, UiTheme.LogoutRed, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnDelTopic.Click += (_, _) => DeleteSelectedTopic();

        pnlRightTop.Controls.AddRange(new Control[] { _txtTopic, btnAddTopic, btnEditTopic, btnDelTopic });

        _gridTopics.Dock = DockStyle.Fill;
        _gridTopics.MainView = _viewTopics;
        _gridTopics.ViewCollection.Add(_viewTopics);
        _viewTopics.GridControl = _gridTopics;
        _viewTopics.OptionsBehavior.Editable = false;
        _viewTopics.OptionsView.ShowGroupPanel = false;
        _viewTopics.Columns.AddVisible(nameof(TopicListItem.Name), "Konu Adı");

        split.Panel2.Controls.Add(_gridTopics);
        split.Panel2.Controls.Add(pnlRightTop);

        Controls.Add(split);
        Load += (_, _) => LoadCourses();
    }

    private void LoadCourses()
    {
        int? keepId = (_viewCourses.GetFocusedRow() as CourseListItem)?.Id;
        var list = _catalog.GetCourses().ToList();
        _gridCourses.DataSource = list;
        int idx = keepId is null ? 0 : list.FindIndex(x => x.Id == keepId);
        if (idx >= 0) _viewCourses.FocusedRowHandle = idx;
        LoadTopics();
    }

    private void LoadTopics()
    {
        if (_viewCourses.GetFocusedRow() is CourseListItem course)
            _gridTopics.DataSource = _catalog.GetTopics(course.Id).ToList();
        else
            _gridTopics.DataSource = new List<TopicListItem>();
    }

    private void EditSelectedCourse()
    {
        if (_viewCourses.GetFocusedRow() is not CourseListItem course) return;
        string? input = XtraInputBox.Show("Yeni ders adını girin:", "Ders Düzenle", course.Name);
        if (string.IsNullOrWhiteSpace(input) || input.Trim() == course.Name) return;
        var res = _catalog.UpdateCourse(_session, course.Id, input);
        ShowResult(res);
        if (res.Success) LoadCourses();
    }

    private void DeleteSelectedCourse()
    {
        if (_viewCourses.GetFocusedRow() is not CourseListItem course) return;
        if (XtraMessageBox.Show($"'{course.Name}' dersini silmek istediğinize emin misiniz?", "Onay",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        var res = _catalog.DeleteCourse(_session, course.Id);
        ShowResult(res);
        if (res.Success) LoadCourses();
    }

    private void EditSelectedTopic()
    {
        if (_viewTopics.GetFocusedRow() is not TopicListItem topic) return;
        string? input = XtraInputBox.Show("Yeni konu adını girin:", "Konu Düzenle", topic.Name);
        if (string.IsNullOrWhiteSpace(input) || input.Trim() == topic.Name) return;
        var res = _catalog.UpdateTopic(_session, topic.Id, input);
        ShowResult(res);
        if (res.Success) LoadCourses();
    }

    private void DeleteSelectedTopic()
    {
        if (_viewTopics.GetFocusedRow() is not TopicListItem topic) return;
        if (XtraMessageBox.Show($"'{topic.Name}' konusunu silmek istediğinize emin misiniz?", "Onay",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        var res = _catalog.DeleteTopic(_session, topic.Id);
        ShowResult(res);
        if (res.Success) LoadCourses();
    }

    private static void ShowResult(OperationResult res)
    {
        if (!res.Success)
            XtraMessageBox.Show(res.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
