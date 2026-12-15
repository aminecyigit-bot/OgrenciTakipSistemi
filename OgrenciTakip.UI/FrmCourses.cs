using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmCourses : XtraForm
{
    private readonly ICatalogService _catalog;
    private readonly UserSession _session;
    private readonly bool _canEdit;

    private readonly GridControl _gridCourses = new();
    private readonly GridView _viewCourses = new();
    private readonly GridControl _gridTopics = new();
    private readonly GridView _viewTopics = new();

    private readonly Panel _pnlTopicsSide = new();
    private readonly LabelControl _lblSelectedCourse = new();
    private readonly TextEdit _txtCourse = new();
    private readonly TextEdit _txtTopic = new();
    private CourseListItem? _activeCourse;

    public FrmCourses(ICatalogService catalog, UserSession session)
    {
        _catalog = catalog;
        _session = session;
        _canEdit = session.IsAdmin || session.IsCoach;

        Text = "Dersler ve Konular";
        BackColor = UiTheme.PageBg;

        // Sol / Ana panel: Ilk acilista sadece Dersler tam genislikte acilir
        var pnlCoursesMain = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.PageBg };

        var pnlLeftTop = new Panel { Dock = DockStyle.Top, Height = _canEdit ? 92 : 44, BackColor = UiTheme.PageBg };

        if (_canEdit)
        {
            _txtCourse.SetBounds(4, 8, 260, 28);
            _txtCourse.Properties.NullValuePrompt = "Yeni ders adı...";
            UiTheme.StyleInput(_txtCourse, UiTheme.BorderSoft, Color.White);

            var btnAddCourse = new SimpleButton { Text = "+ Ders Ekle" };
            btnAddCourse.SetBounds(274, 8, 120, 30);
            btnAddCourse.Cursor = Cursors.Hand;
            UiTheme.StyleFlatButton(btnAddCourse, UiTheme.NavySoft, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
            btnAddCourse.Click += (_, _) =>
            {
                var res = _catalog.AddCourse(_session, _txtCourse.Text);
                ShowResult(res);
                if (res.Success) { _txtCourse.Text = string.Empty; LoadCourses(); }
            };

            var btnEditCourse = new SimpleButton { Text = "✏️ Adını Düzenle" };
            btnEditCourse.SetBounds(4, 48, 140, 32);
            btnEditCourse.Cursor = Cursors.Hand;
            UiTheme.StyleFlatButton(btnEditCourse, Color.FromArgb(30, 170, 120), Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
            btnEditCourse.Click += (_, _) => EditSelectedCourse();

            var btnDelCourse = new SimpleButton { Text = "🗑️ Dersi Sil" };
            btnDelCourse.SetBounds(154, 48, 115, 32);
            btnDelCourse.Cursor = Cursors.Hand;
            UiTheme.StyleFlatButton(btnDelCourse, UiTheme.LogoutRed, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
            btnDelCourse.Click += (_, _) => DeleteSelectedCourse();

            var lblGuide = new LabelControl
            {
                Text = "Konularını görmek istediğiniz dersin üzerine tıklayın.",
                Location = new Point(284, 56)
            };
            lblGuide.Appearance.ForeColor = UiTheme.TextMuted;

            pnlLeftTop.Controls.AddRange(new Control[] { _txtCourse, btnAddCourse, btnEditCourse, btnDelCourse, lblGuide });
        }
        else
        {
            var lblReadOnly = new LabelControl
            {
                Text = "📚 Kayıtlı dersler listelenir. Konularını görmek için bir derse tıklayın.",
                Location = new Point(6, 14)
            };
            lblReadOnly.Appearance.ForeColor = UiTheme.TextMuted;
            pnlLeftTop.Controls.Add(lblReadOnly);
        }

        _gridCourses.Dock = DockStyle.Fill;
        _gridCourses.MainView = _viewCourses;
        _gridCourses.ViewCollection.Add(_viewCourses);
        _viewCourses.GridControl = _gridCourses;
        _viewCourses.OptionsBehavior.Editable = false;
        _viewCourses.OptionsView.ShowGroupPanel = false;
        _viewCourses.Columns.AddVisible(nameof(CourseListItem.Name), "Ders Adı");
        _viewCourses.Columns.AddVisible(nameof(CourseListItem.TopicCount), "Konu Sayısı");

        // Derse tiklandiginda o dersin konular panelini ac
        _viewCourses.RowClick += (_, e) =>
        {
            if (e.RowHandle >= 0 && _viewCourses.GetRow(e.RowHandle) is CourseListItem course)
                OpenTopicsForCourse(course);
        };

        pnlCoursesMain.Controls.Add(_gridCourses);
        pnlCoursesMain.Controls.Add(pnlLeftTop);

        // Sag panel: Baslangicta gizli, derse tiklaninca acilir
        _pnlTopicsSide.Dock = DockStyle.Right;
        _pnlTopicsSide.Width = 490;
        _pnlTopicsSide.Padding = new Padding(14, 0, 0, 0);
        _pnlTopicsSide.BackColor = UiTheme.PageBg;
        _pnlTopicsSide.Visible = false;

        var pnlRightTop = new Panel { Dock = DockStyle.Top, Height = _canEdit ? 124 : 46, BackColor = UiTheme.PageBg };

        _lblSelectedCourse.Text = "Seçili Ders Konuları";
        _lblSelectedCourse.Location = new Point(4, 10);
        _lblSelectedCourse.Appearance.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        _lblSelectedCourse.Appearance.ForeColor = UiTheme.NavyDark;

        var btnCloseTopics = new SimpleButton { Text = "✕ Kapat" };
        btnCloseTopics.SetBounds(_pnlTopicsSide.Width - 102, 6, 84, 28);
        btnCloseTopics.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCloseTopics.Cursor = Cursors.Hand;
        UiTheme.StyleFlatButton(btnCloseTopics, UiTheme.NavySoft, Color.White, new Font("Segoe UI", 8.5f, FontStyle.Bold));
        btnCloseTopics.Click += (_, _) =>
        {
            _activeCourse = null;
            _pnlTopicsSide.Visible = false;
        };

        pnlRightTop.Controls.AddRange(new Control[] { _lblSelectedCourse, btnCloseTopics });

        if (_canEdit)
        {
            _txtTopic.SetBounds(4, 42, 320, 28);
            _txtTopic.Properties.NullValuePrompt = "Bu derse yeni konu adı...";
            UiTheme.StyleInput(_txtTopic, UiTheme.BorderSoft, Color.White);

            var btnAddTopic = new SimpleButton { Text = "+ Konu Ekle" };
            btnAddTopic.SetBounds(332, 42, 138, 30);
            btnAddTopic.Cursor = Cursors.Hand;
            UiTheme.StyleFlatButton(btnAddTopic, UiTheme.OrangeAccent, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
            btnAddTopic.Click += (_, _) =>
            {
                if (_activeCourse is null) return;
                var res = _catalog.AddTopic(_session, _activeCourse.Id, _txtTopic.Text);
                ShowResult(res);
                if (res.Success) { _txtTopic.Text = string.Empty; LoadCourses(); }
            };

            var btnEditTopic = new SimpleButton { Text = "✏️ Konuyu Düzenle" };
            btnEditTopic.SetBounds(4, 82, 148, 32);
            btnEditTopic.Cursor = Cursors.Hand;
            UiTheme.StyleFlatButton(btnEditTopic, Color.FromArgb(30, 170, 120), Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
            btnEditTopic.Click += (_, _) => EditSelectedTopic();

            var btnDelTopic = new SimpleButton { Text = "🗑️ Konuyu Sil" };
            btnDelTopic.SetBounds(162, 82, 120, 32);
            btnDelTopic.Cursor = Cursors.Hand;
            UiTheme.StyleFlatButton(btnDelTopic, UiTheme.LogoutRed, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
            btnDelTopic.Click += (_, _) => DeleteSelectedTopic();

            pnlRightTop.Controls.AddRange(new Control[] { _txtTopic, btnAddTopic, btnEditTopic, btnDelTopic });
        }

        _gridTopics.Dock = DockStyle.Fill;
        _gridTopics.MainView = _viewTopics;
        _gridTopics.ViewCollection.Add(_viewTopics);
        _viewTopics.GridControl = _gridTopics;
        _viewTopics.OptionsBehavior.Editable = false;
        _viewTopics.OptionsView.ShowGroupPanel = false;
        _viewTopics.Columns.AddVisible(nameof(TopicListItem.Name), "Konu Adı");

        _pnlTopicsSide.Controls.Add(_gridTopics);
        _pnlTopicsSide.Controls.Add(pnlRightTop);

        Controls.Add(pnlCoursesMain);
        Controls.Add(_pnlTopicsSide);
        Load += (_, _) => LoadCourses();
    }

    private void LoadCourses()
    {
        var list = _catalog.GetCourses().ToList();
        _gridCourses.DataSource = list;

        if (_activeCourse is not null)
        {
            var refreshed = list.FirstOrDefault(x => x.Id == _activeCourse.Id);
            if (refreshed is not null)
                OpenTopicsForCourse(refreshed);
            else
            {
                _activeCourse = null;
                _pnlTopicsSide.Visible = false;
            }
        }
    }

    private void OpenTopicsForCourse(CourseListItem course)
    {
        _activeCourse = course;
        _lblSelectedCourse.Text = $"📘 {course.Name} — Konular ({course.TopicCount})";
        _gridTopics.DataSource = _catalog.GetTopics(course.Id).ToList();
        _pnlTopicsSide.Visible = true;
        UiTheme.AutoLayoutColumns(_gridTopics, _viewTopics);
    }

    private void EditSelectedCourse()
    {
        if (!_canEdit || _viewCourses.GetFocusedRow() is not CourseListItem course) return;
        string? input = XtraInputBox.Show("Yeni ders adını girin:", "Ders Düzenle", course.Name);
        if (string.IsNullOrWhiteSpace(input) || input.Trim() == course.Name) return;
        var res = _catalog.UpdateCourse(_session, course.Id, input);
        ShowResult(res);
        if (res.Success) LoadCourses();
    }

    private void DeleteSelectedCourse()
    {
        if (!_canEdit || _viewCourses.GetFocusedRow() is not CourseListItem course) return;
        if (XtraMessageBox.Show($"'{course.Name}' dersini silmek istediğinize emin misiniz?", "Onay",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        var res = _catalog.DeleteCourse(_session, course.Id);
        ShowResult(res);
        if (res.Success) LoadCourses();
    }

    private void EditSelectedTopic()
    {
        if (!_canEdit || _viewTopics.GetFocusedRow() is not TopicListItem topic) return;
        string? input = XtraInputBox.Show("Yeni konu adını girin:", "Konu Düzenle", topic.Name);
        if (string.IsNullOrWhiteSpace(input) || input.Trim() == topic.Name) return;
        var res = _catalog.UpdateTopic(_session, topic.Id, input);
        ShowResult(res);
        if (res.Success) LoadCourses();
    }

    private void DeleteSelectedTopic()
    {
        if (!_canEdit || _viewTopics.GetFocusedRow() is not TopicListItem topic) return;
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
