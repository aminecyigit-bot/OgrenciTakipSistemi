using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmCourses : XtraForm
{
    private readonly ICatalogService _catalog;
    private readonly GridControl _gridCourses = new();
    private readonly GridView _viewCourses = new();
    private readonly GridControl _gridTopics = new();
    private readonly GridView _viewTopics = new();

    public FrmCourses(ICatalogService catalog)
    {
        _catalog = catalog;

        Text = "Dersler ve Konular";
        ClientSize = new Size(820, 500);
        StartPosition = FormStartPosition.CenterParent;

        var btnAddCourse = new SimpleButton { Text = "Ders Ekle" };
        btnAddCourse.SetBounds(10, 10, 130, 32);
        btnAddCourse.Click += (s, e) => AddCourse();

        var btnAddTopic = new SimpleButton { Text = "Seçili Derse Konu Ekle" };
        btnAddTopic.SetBounds(150, 10, 190, 32);
        btnAddTopic.Click += (s, e) => AddTopic();

        SetupGrid(_gridCourses, _viewCourses, new Rectangle(10, 52, 380, 438));
        _viewCourses.Columns.AddVisible(nameof(CourseListItem.Name), "Ders");
        _viewCourses.Columns.AddVisible(nameof(CourseListItem.TopicCount), "Konu Sayısı");
        _viewCourses.FocusedRowChanged += (s, e) => LoadTopics();

        SetupGrid(_gridTopics, _viewTopics, new Rectangle(400, 52, 410, 438));
        _viewTopics.Columns.AddVisible(nameof(TopicListItem.CourseName), "Ders");
        _viewTopics.Columns.AddVisible(nameof(TopicListItem.Name), "Konu");

        Controls.AddRange(new Control[] { btnAddCourse, btnAddTopic, _gridCourses, _gridTopics });
        Load += (s, e) => LoadCourses();
    }

    private static void SetupGrid(GridControl grid, GridView view, Rectangle bounds)
    {
        grid.MainView = view;
        grid.ViewCollection.Add(view);
        view.GridControl = grid;
        grid.SetBounds(bounds.X, bounds.Y, bounds.Width, bounds.Height);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        view.OptionsBehavior.Editable = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ColumnAutoWidth = true;
    }

    private void LoadCourses()
    {
        int? keepId = (_viewCourses.GetFocusedRow() as CourseListItem)?.Id;

        var list = _catalog.GetCourses().ToList();
        _gridCourses.DataSource = list;

        int index = keepId is null ? 0 : list.FindIndex(c => c.Id == keepId);
        if (index >= 0)
            _viewCourses.FocusedRowHandle = index;

        LoadTopics();
    }

    private void LoadTopics()
    {
        if (_viewCourses.GetFocusedRow() is CourseListItem course)
            _gridTopics.DataSource = _catalog.GetTopics(course.Id).ToList();
        else
            _gridTopics.DataSource = new List<TopicListItem>();
    }

    private void AddCourse()
    {
        using var input = new FrmInput("Yeni Ders", "Ders adı:");
        if (input.ShowDialog(this) != DialogResult.OK) return;

        ShowIfFailed(_catalog.AddCourse(input.Value));
        LoadCourses();
    }

    private void AddTopic()
    {
        if (_viewCourses.GetFocusedRow() is not CourseListItem course)
        {
            XtraMessageBox.Show("Önce soldaki listeden bir ders seçin.");
            return;
        }

        using var input = new FrmInput("Yeni Konu", course.Name + " dersi için konu adı:");
        if (input.ShowDialog(this) != DialogResult.OK) return;

        ShowIfFailed(_catalog.AddTopic(course.Id, input.Value));
        LoadCourses();
    }

    private static void ShowIfFailed(OperationResult result)
    {
        if (!result.Success)
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
