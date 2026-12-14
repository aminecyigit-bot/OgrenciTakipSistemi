using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public sealed record SubjectPerformanceRow(
    string CourseName,
    int TotalMinutes,
    int TotalQuestions,
    int AiQuestionsSolved,
    string AiAccuracy);

public class FrmPerformanceReport : XtraForm
{
    private readonly IStudyService _study;
    private readonly IPlannerService _planner;
    private readonly UserSession _session;
    private readonly GridControl _gridPerf = new();
    private readonly GridView _viewPerf = new();
    private readonly LabelControl _lblAlerts = new();

    public FrmPerformanceReport(IStudyService study, IPlannerService planner, UserSession session)
    {
        _study = study;
        _planner = planner;
        _session = session;
        Text = "Performans Raporu ve Bildirimler";

        var pnlBanner = new PanelControl { Dock = DockStyle.Top, Height = 86 };
        pnlBanner.Appearance.BackColor = Color.FromArgb(255, 238, 230);
        pnlBanner.Appearance.Options.UseBackColor = true;

        _lblAlerts.Location = new Point(16, 14);
        _lblAlerts.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _lblAlerts.Width = 780;
        _lblAlerts.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _lblAlerts.Appearance.ForeColor = UiTheme.NavyDark;

        var btnExport = new SimpleButton { Text = "📊 Raporu Excel'e Aktar" };
        btnExport.Dock = DockStyle.Right;
        btnExport.Width = 190;
        UiTheme.StyleFlatButton(btnExport, Color.FromArgb(30, 170, 120), Color.White, new Font("Segoe UI", 9.5f, FontStyle.Bold));
        btnExport.Click += (_, _) => ExportExcel();

        pnlBanner.Controls.Add(_lblAlerts);
        pnlBanner.Controls.Add(btnExport);

        _gridPerf.Dock = DockStyle.Fill;
        _gridPerf.MainView = _viewPerf;
        _gridPerf.ViewCollection.Add(_viewPerf);
        _viewPerf.GridControl = _gridPerf;
        _viewPerf.OptionsBehavior.Editable = false;
        _viewPerf.OptionsView.ShowGroupPanel = false;

        _viewPerf.Columns.AddVisible(nameof(SubjectPerformanceRow.CourseName), "Ders");
        _viewPerf.Columns.AddVisible(nameof(SubjectPerformanceRow.TotalMinutes), "Toplam Çalışma (dk)");
        _viewPerf.Columns.AddVisible(nameof(SubjectPerformanceRow.TotalQuestions), "Çözülen Soru");
        _viewPerf.Columns.AddVisible(nameof(SubjectPerformanceRow.AiQuestionsSolved), "AI Hata Defteri Kaydı");
        _viewPerf.Columns.AddVisible(nameof(SubjectPerformanceRow.AiAccuracy), "Durum Değerlendirmesi");

        Controls.Add(_gridPerf);
        Controls.Add(pnlBanner);
        Load += (_, _) => LoadReport();
    }

    private void LoadReport()
    {
        var logs = _study.GetMyLogs(_session.Id);
        var mistakes = _planner.GetMistakes(_session.Id);
        var tasks = _planner.GetTasks(_session);

        int overdue = tasks.Count(t => !t.IsCompleted && t.DueDate.Date < DateTime.Today);
        int todayCount = tasks.Count(t => !t.IsCompleted && t.DueDate.Date == DateTime.Today);
        _lblAlerts.Text = $"🔔 Görev Bildirimleri:  Geciken {overdue} görev  •  Bugün tamamlanacak {todayCount} görev  •  Hata defterinde bekleyen {mistakes.Count} soru";

        var rows = logs
            .GroupBy(l => l.Course)
            .Select(g =>
            {
                int mins = g.Sum(x => x.Minutes);
                int qs = g.Sum(x => x.QuestionsSolved);
                int err = mistakes.Count(m => m.CourseName == g.Key);
                string status = err > 5 ? "Tekrar Önerilir" : qs >= 100 ? "İyi İlerleme" : "Geliştiriliyor";
                return new SubjectPerformanceRow(g.Key, mins, qs, err, status);
            })
            .OrderByDescending(r => r.TotalQuestions)
            .ToList();

        _gridPerf.DataSource = rows;
        UiTheme.AutoLayoutColumns(_gridPerf, _viewPerf);
    }

    private void ExportExcel()
    {
        using var sfd = new SaveFileDialog
        {
            Title = "Performans Raporunu Kaydet",
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"Rota_Performans_{DateTime.Today:yyyyMMdd}.xlsx"
        };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;
        _gridPerf.ExportToXlsx(sfd.FileName);
        XtraMessageBox.Show("Performans raporu Excel olarak kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
