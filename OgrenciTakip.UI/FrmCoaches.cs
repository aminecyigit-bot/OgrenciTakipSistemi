using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmCoaches : XtraForm
{
    private readonly IStudentService _students;
    private readonly UserSession _session;
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();

    public FrmCoaches(IStudentService students, UserSession session)
    {
        _students = students;
        _session = session;

        Text = "Koçlar";
        BackColor = UiTheme.PageBg;

        var topBar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = UiTheme.PageBg };

        var lblHint = new LabelControl
        {
            Text = "Koç detay kartını açmak için satır sonundaki (i) simgesine tıklayın.",
            Location = new Point(6, 15)
        };
        lblHint.Appearance.ForeColor = UiTheme.TextMuted;

        var btnRefresh = new CircularRefreshButton
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(topBar.Width - 40, 7)
        };
        btnRefresh.Click += (_, _) => LoadData();

        topBar.Controls.AddRange(new Control[] { lblHint, btnRefresh });

        var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4), BackColor = UiTheme.PageBg };
        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _view.OptionsBehavior.Editable = false;
        _view.OptionsView.ShowGroupPanel = false;

        _view.Columns.AddVisible(nameof(CoachListItem.FullName), "Koç");
        _view.Columns.AddVisible(nameof(CoachListItem.Email), "E-posta");
        _view.Columns.AddVisible(nameof(CoachListItem.IsActive), "Aktif");
        _view.Columns.AddVisible(nameof(CoachListItem.StudentCount), "Öğrenci Sayısı");
        _view.Columns.AddVisible(nameof(CoachListItem.Students), "Öğrenciler");

        UiTheme.AttachCircularInfoColumn(_grid, _view, OpenCoachDetail);

        _view.DoubleClick += (_, _) =>
        {
            var hit = _view.CalcHitInfo(_grid.PointToClient(Control.MousePosition));
            if (hit.InRow || hit.InRowCell) OpenCoachDetail();
        };

        gridHost.Controls.Add(_grid);
        Controls.Add(gridHost);
        Controls.Add(topBar);
        Load += (_, _) => LoadData();
    }

    private void LoadData() => _grid.DataSource = _students.GetCoaches(_session).ToList();

    private void OpenCoachDetail()
    {
        if (_view.GetFocusedRow() is not CoachListItem coach) return;
        using var dialog = FrmUserDetail.ForCoach(coach);
        dialog.ShowDialog(this);
    }
}
