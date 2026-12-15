using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

// Hata Defteri: sabit satir yuksekligi, her satirda Detay butonu ve cift tiklama destegi.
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
            Text = "Yanlış yaptığın sorular burada listelenir. Çözümü görmek için satıra çift tıkla veya sağdaki 'Detay' butonuna bas.",
            Location = new Point(16, 19)
        };
        lbl.Appearance.ForeColor = UiTheme.TextMuted;

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 360,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 10, 12, 0),
            BackColor = Color.Transparent
        };

        var btnLearned = new SimpleButton { Text = "✔ Öğrendim (Listeden Çıkar)", Size = new Size(215, 34), Margin = new Padding(8, 0, 0, 0) };
        UiTheme.StyleFlatButton(btnLearned, Color.FromArgb(30, 170, 120), Color.White, new Font("Segoe UI", 9f, FontStyle.Bold));
        btnLearned.Click += (_, _) => MarkLearned();

        flow.Controls.Add(btnLearned);
        pnlTop.Controls.AddRange(new Control[] { lbl, flow });

        _grid.Dock = DockStyle.Fill;
        _grid.Tag = "CompactRows"; // Tum satirlar esit yukseklikte (36px) kalir
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _view.GridControl = _grid;
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseDown;

        var colDate = _view.Columns.AddVisible(nameof(MistakeItem.QuizDate), "Test Tarihi");
        colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDate.DisplayFormat.FormatString = "dd.MM.yyyy";
        colDate.OptionsColumn.AllowEdit = false;

        var colCourse = _view.Columns.AddVisible(nameof(MistakeItem.CourseName), "Ders");
        colCourse.OptionsColumn.AllowEdit = false;

        var colTopic = _view.Columns.AddVisible(nameof(MistakeItem.TopicName), "Konu");
        colTopic.OptionsColumn.AllowEdit = false;

        var colQ = _view.Columns.AddVisible(nameof(MistakeItem.QuestionText), "Soru Özeti");
        colQ.OptionsColumn.AllowEdit = false;

        var colAns = _view.Columns.AddVisible(nameof(MistakeItem.StudentAnswer), "Senin Cevabın");
        colAns.OptionsColumn.AllowEdit = false;

        var colCorrect = _view.Columns.AddVisible(nameof(MistakeItem.CorrectOption), "Doğru");
        colCorrect.OptionsColumn.AllowEdit = false;

        // Her satirin saginda tiklanabilir Detay butonu
        var colAction = _view.Columns.AddVisible("ActionDetail", "İşlem");
        colAction.Tag = "ActionCol";
        colAction.UnboundType = DevExpress.Data.UnboundColumnType.String;
        colAction.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        colAction.AppearanceHeader.Options.UseTextOptions = true;

        var btnEditRepo = new RepositoryItemButtonEdit();
        btnEditRepo.TextEditStyle = TextEditStyles.HideTextEditor;
        btnEditRepo.Buttons[0].Caption = "Detay";
        btnEditRepo.Buttons[0].Kind = ButtonPredefines.Glyph;
        btnEditRepo.Buttons[0].Appearance.BackColor = UiTheme.OrangeAccent;
        btnEditRepo.Buttons[0].Appearance.ForeColor = Color.White;
        btnEditRepo.Buttons[0].Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        btnEditRepo.Buttons[0].Appearance.Options.UseBackColor = true;
        btnEditRepo.Buttons[0].Appearance.Options.UseForeColor = true;
        btnEditRepo.Buttons[0].Appearance.Options.UseFont = true;
        btnEditRepo.ButtonClick += (_, _) => OpenDetail();

        _grid.RepositoryItems.Add(btnEditRepo);
        colAction.ColumnEdit = btnEditRepo;
        colAction.OptionsColumn.AllowEdit = true;

        _view.DoubleClick += (_, _) =>
        {
            var hit = _view.CalcHitInfo(_grid.PointToClient(Control.MousePosition));
            if (hit.InRow || hit.InRowCell)
                OpenDetail();
        };

        Controls.Add(_grid);
        Controls.Add(pnlTop);
        Load += (_, _) => LoadData();
    }

    private void LoadData() => _grid.DataSource = _planner.GetMistakes(_session.Id).ToList();

    private void OpenDetail()
    {
        if (_view.GetFocusedRow() is not MistakeItem item) return;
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
