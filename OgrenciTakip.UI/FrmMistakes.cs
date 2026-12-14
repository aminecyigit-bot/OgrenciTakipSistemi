using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

// Hata Defteri: AI testlerinde yanlış yapılan sorular. Satıra çift tıklayınca tam detay açılır.
public class FrmMistakes : XtraForm
{
    private readonly IPlannerService _planner;
    private readonly UserSession _session;
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();

    public FrmMistakes(IPlannerService planner, UserSession session)
    {
        _planner = planner;
        _session = session;

        Text = "Hata Defteri";
        var pnlTop = new PanelControl { Dock = DockStyle.Top, Height = 56 };

        var lbl = new LabelControl
        {
            Text = "Yanlış ya da boş bıraktığın sorular burada birikir. Tam çözüm için satıra çift tıkla.",
            Location = new Point(16, 19)
        };
        lbl.Appearance.ForeColor = UiTheme.TextMuted;

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 430,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 10, 12, 0),
            BackColor = Color.Transparent
        };

        var btnLearned = new SimpleButton { Text = "✔ Öğrendim (Listeden Çıkar)", Size = new Size(215, 34), Margin = new Padding(8, 0, 0, 0) };
        UiTheme.StyleFlatButton(btnLearned, Color.FromArgb(30, 170, 120), Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnLearned.Click += (s, e) => MarkLearned();

        var btnDetail = new SimpleButton { Text = "Soruyu Aç", Size = new Size(130, 34), Margin = new Padding(8, 0, 0, 0) };
        UiTheme.StyleFlatButton(btnDetail, UiTheme.OrangeAccent, Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnDetail.Click += (s, e) => OpenDetail();

        flow.Controls.Add(btnLearned);
        flow.Controls.Add(btnDetail);
        pnlTop.Controls.AddRange(new Control[] { lbl, flow });

        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _view.OptionsBehavior.Editable = false;
        _view.OptionsView.ShowGroupPanel = false;

        var colDate = _view.Columns.AddVisible(nameof(MistakeItem.QuizDate), "Test Tarihi");
        colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy";
        _view.Columns.AddVisible(nameof(MistakeItem.CourseName), "Ders");
        _view.Columns.AddVisible(nameof(MistakeItem.TopicName), "Konu");
        _view.Columns.AddVisible(nameof(MistakeItem.QuestionText), "Soru");
        _view.Columns.AddVisible(nameof(MistakeItem.StudentAnswer), "Senin Cevabın");
        _view.Columns.AddVisible(nameof(MistakeItem.CorrectOption), "Doğru Cevap");
        _view.Columns.AddVisible(nameof(MistakeItem.Explanation), "Çözüm Açıklaması");

        _view.DoubleClick += (s, e) =>
        {
            var hit = _view.CalcHitInfo(_grid.PointToClient(Control.MousePosition));
            if (hit.InRow || hit.InRowCell)
                OpenDetail();
        };

        Controls.Add(_grid);
        Controls.Add(pnlTop);
        Load += (s, e) => LoadData();
    }

    private void LoadData() => _grid.DataSource = _planner.GetMistakes(_session.Id).ToList();

    private void OpenDetail()
    {
        if (_view.GetFocusedRow() is not MistakeItem item)
        {
            XtraMessageBox.Show("Önce listeden bir soru seçin.");
            return;
        }

        using var dialog = new FrmMistakeDetail(_planner, _session, item.QuestionId);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            LoadData();
    }

    private void MarkLearned()
    {
        if (_view.GetFocusedRow() is not MistakeItem item)
        {
            XtraMessageBox.Show("Önce listeden bir soru seçin.");
            return;
        }

        var res = _planner.MarkMistakeReviewed(_session.Id, item.QuestionId);
        XtraMessageBox.Show(res.Message, "Hata Defteri", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadData();
    }
}
