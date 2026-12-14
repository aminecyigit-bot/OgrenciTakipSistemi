using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

// Hata Defteri: AI testlerinde yanlış yapılan soruların tekrarı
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
        var pnlTop = new PanelControl { Dock = DockStyle.Top, Height = 52 };

        var lbl = new LabelControl
        {
            Text = "AI testlerinde yanlış yaptığınız veya boş bıraktığınız sorular burada birikir.",
            Location = new Point(16, 17)
        };
        lbl.Appearance.ForeColor = Color.FromArgb(70, 78, 130);

        var btnLearned = new SimpleButton { Text = "✔ Öğrendim (Listeden Çıkar)" };
        btnLearned.SetBounds(740, 10, 210, 32);
        btnLearned.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLearned.Appearance.BackColor = Color.FromArgb(242, 105, 70);
        btnLearned.Appearance.ForeColor = Color.White;
        btnLearned.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnLearned.Click += (s, e) => MarkLearned();

        pnlTop.Controls.AddRange(new Control[] { lbl, btnLearned });

        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _view.OptionsBehavior.Editable = false;
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ColumnAutoWidth = true;
        _view.OptionsView.RowAutoHeight = true;

        _view.Columns.AddVisible(nameof(MistakeItem.CourseName), "Ders");
        _view.Columns.AddVisible(nameof(MistakeItem.TopicName), "Konu");
        _view.Columns.AddVisible(nameof(MistakeItem.QuestionText), "Soru");
        _view.Columns.AddVisible(nameof(MistakeItem.StudentAnswer), "Senin Cevabın");
        _view.Columns.AddVisible(nameof(MistakeItem.CorrectOption), "Doğru Cevap");
        _view.Columns.AddVisible(nameof(MistakeItem.Explanation), "Çözüm Açıklaması");

        Controls.Add(_grid);
        Controls.Add(pnlTop);
        Load += (s, e) => LoadData();
    }

    private void LoadData() => _grid.DataSource = _planner.GetMistakes(_session.Id).ToList();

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
