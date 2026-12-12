using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

// Videodaki "Konu İlerlemesi" Kartları Ekranı
public class FrmTopicProgress : XtraForm
{
    private readonly IPlannerService _planner;
    private readonly UserSession _session;
    private readonly FlowLayoutPanel _flowCards = new();
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();
    private int? _selectedCourseId;

    public FrmTopicProgress(IPlannerService planner, UserSession session)
    {
        _planner = planner;
        _session = session;

        Text = "Konu İlerlemesi";
        ClientSize = new Size(1000, 640);
        BackColor = Color.FromArgb(246, 246, 251);

        _flowCards.Dock = DockStyle.Top;
        _flowCards.Height = 165;
        _flowCards.AutoScroll = true;
        _flowCards.Padding = new Padding(16, 14, 16, 8);
        _flowCards.BackColor = Color.Transparent;

        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ColumnAutoWidth = true;

        var colDone = _view.Columns.AddVisible(nameof(TopicProgressItem.IsCompleted), "Tamamlandı");
        _view.Columns.AddVisible(nameof(TopicProgressItem.CourseName), "Ders");
        _view.Columns.AddVisible(nameof(TopicProgressItem.TopicName), "Konu");

        foreach (GridColumn col in _view.Columns)
            col.OptionsColumn.AllowEdit = false;
        colDone.OptionsColumn.AllowEdit = true;

        var chk = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
        chk.EditValueChanged += (s, e) => _view.PostEditor();
        _grid.RepositoryItems.Add(chk);
        colDone.ColumnEdit = chk;
        _view.CellValueChanged += (s, e) =>
        {
            if (e.Column.FieldName != nameof(TopicProgressItem.IsCompleted)) return;
            if (_view.GetRow(e.RowHandle) is not TopicProgressItem item) return;
            _planner.SetTopicCompleted(_session.Id, item.TopicId, item.IsCompleted);
            BeginInvoke(new Action(RefreshAll));
        };

        Controls.Add(_grid);
        Controls.Add(_flowCards);
        Load += (s, e) => RefreshAll();
    }

    private void RefreshAll()
    {
        _flowCards.Controls.Clear();
        var cards = _planner.GetCourseCards(_session.Id);

        foreach (var c in cards)
        {
            var course = c;
            var card = new Panel
            {
                Size = new Size(215, 134),
                Margin = new Padding(0, 0, 14, 10),
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.FromArgb(66, 74, 128)
            };

            var lblPct = new Label
            {
                Text = $"%{course.Percentage}",
                Location = new Point(12, 14),
                Size = new Size(58, 38),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(240, 160, 120),
                Font = new Font("Segoe UI", 13, FontStyle.Bold)
            };

            var lblName = new Label
            {
                Text = $"{course.CourseName}\n{course.CompletedTopics}/{course.TotalTopics} konu",
                Location = new Point(74, 14),
                Size = new Size(130, 42),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            header.Controls.AddRange(new Control[] { lblPct, lblName });

            var btnFilter = new SimpleButton
            {
                Text = _selectedCourseId == course.CourseId ? "Tüm Dersleri Göster" : "Konuları Filtrele",
                Dock = DockStyle.Bottom,
                Height = 32
            };
            btnFilter.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            btnFilter.Appearance.BackColor = Color.FromArgb(230, 120, 85);
            btnFilter.Appearance.ForeColor = Color.White;
            btnFilter.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            btnFilter.Click += (s, e) =>
            {
                _selectedCourseId = _selectedCourseId == course.CourseId ? null : course.CourseId;
                RefreshAll();
            };

            card.Controls.Add(btnFilter);
            card.Controls.Add(header);
            _flowCards.Controls.Add(card);
        }

        _grid.DataSource = _planner.GetTopicChecklist(_session.Id, _selectedCourseId).ToList();
    }
}
