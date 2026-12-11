using DevExpress.XtraEditors;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmHome : XtraForm
{
    private readonly IDashboardService _dashboard;
    private readonly IPlannerService _planner;
    private readonly IExamService _exams;
    private readonly UserSession _session;
    private readonly Action<string> _navigate;

    public FrmHome(IDashboardService dashboard, IPlannerService planner, IExamService exams, UserSession session, Action<string> navigate)
    {
        _dashboard = dashboard;
        _planner = planner;
        _exams = exams;
        _session = session;
        _navigate = navigate;

        Text = "Ana Sayfa";
        BackColor = UiTheme.PageBg;
        AutoScroll = true;

        RenderDashboard();
        Resize += (_, _) => RenderDashboard();
    }

    private void RenderDashboard()
    {
        SuspendLayout();
        Controls.Clear();

        var summary = _dashboard.GetSummary(_session);
        int width = Math.Max(820, (ClientSize.Width > 100 ? ClientSize.Width : 1080) - 48);

        // 1. Üst Karşılama Kartı & Sağ Üst Oval Sayaç Rozetleri
        var banner = new Panel
        {
            Location = new Point(24, 18),
            Size = new Size(width, 98),
            BackColor = Color.White
        };
        UiTheme.ApplyRoundCorners(banner, 18);

        string greeting = DateTime.Now.Hour < 12 ? "Günaydın" : (DateTime.Now.Hour < 18 ? "Merhaba" : "İyi Akşamlar");
        var lblHead = new LabelControl
        {
            Text = $"{greeting}, {_session.FullName}!",
            Location = new Point(24, 20),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblHead.Appearance.Font = new Font("Segoe UI", 15.5f, FontStyle.Bold);
        lblHead.Appearance.ForeColor = UiTheme.NavyDark;

        var lblSub = new LabelControl
        {
            Text = $"{DateTime.Today:dd MMMM yyyy dddd}   •   {summary.Subheadline}",
            Location = new Point(26, 56),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblSub.Appearance.Font = new Font("Segoe UI", 9.5f);
        lblSub.Appearance.ForeColor = UiTheme.TextMuted;

        banner.Controls.AddRange(new Control[] { lblHead, lblSub });

        int badgeX = width - 356;
        for (int i = 0; i < Math.Min(3, summary.Cards.Count); i++)
        {
            var c = summary.Cards[i];
            var badge = new Panel
            {
                Location = new Point(badgeX + (i * 112), 16),
                Size = new Size(104, 66),
                BackColor = UiTheme.NavyDark
            };
            UiTheme.ApplyRoundCorners(badge, 14);

            var lblVal = new Label
            {
                Text = c.Value,
                Dock = DockStyle.Top,
                Height = 38,
                TextAlign = ContentAlignment.BottomCenter,
                ForeColor = i == 0 ? Color.FromArgb(251, 146, 60) : Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            var lblTit = new Label
            {
                Text = c.Title,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopCenter,
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 7.5f)
            };
            badge.Controls.Add(lblTit);
            badge.Controls.Add(lblVal);
            banner.Controls.Add(badge);
        }

        Controls.Add(banner);

        // 2. Orta Sol: Bugünün Görevleri & Ödevler
        int leftW = (int)(width * 0.62);
        int rightW = width - leftW - 18;

        var pnlTasks = new Panel
        {
            Location = new Point(24, 132),
            Size = new Size(leftW, 246),
            BackColor = Color.White
        };
        UiTheme.ApplyRoundCorners(pnlTasks, 18);

        var tasks = _planner.GetTasks(_session);
        int doneCount = tasks.Count(t => t.IsCompleted);
        int pct = tasks.Count == 0 ? 0 : (int)Math.Round(100.0 * doneCount / tasks.Count);

        var lblTaskHead = new LabelControl
        {
            Text = _session.IsStudent ? "Bugünün Görevleri ve Ödevler" : "Atanan Öğrenci Görevleri",
            Location = new Point(20, 16),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblTaskHead.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblTaskHead.Appearance.ForeColor = UiTheme.NavyDark;

        var btnAllProgram = new SimpleButton { Text = "Tüm Program →" };
        btnAllProgram.SetBounds(leftW - 140, 12, 122, 30);
        btnAllProgram.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        btnAllProgram.Appearance.BackColor = Color.FromArgb(255, 243, 232);
        btnAllProgram.Appearance.ForeColor = Color.FromArgb(234, 88, 12);
        btnAllProgram.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        btnAllProgram.Cursor = Cursors.Hand;
        UiTheme.ApplyRoundCorners(btnAllProgram, 10);
        btnAllProgram.Click += (_, _) => _navigate("Programım");

        var lblPct = new LabelControl
        {
            Text = $"{doneCount}/{tasks.Count} görev tamamlandı   (%{pct})",
            Location = new Point(20, 46),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblPct.Appearance.ForeColor = Color.FromArgb(22, 163, 74);
        lblPct.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

        pnlTasks.Controls.AddRange(new Control[] { lblTaskHead, btnAllProgram, lblPct });

        int ty = 78;
        if (tasks.Count == 0)
        {
            var empty = new LabelControl
            {
                Text = "Henüz görev eklenmemiş. 'Tüm Program' butonundan yeni görev ekleyebilirsiniz.",
                Location = new Point(20, 92)
            };
            empty.Appearance.ForeColor = UiTheme.TextMuted;
            pnlTasks.Controls.Add(empty);
        }
        else
        {
            foreach (var t in tasks.Take(4))
            {
                var task = t;
                var row = new Panel
                {
                    Location = new Point(20, ty),
                    Size = new Size(leftW - 40, 35),
                    BackColor = task.IsCompleted ? Color.FromArgb(240, 253, 244) : Color.FromArgb(248, 250, 252)
                };
                UiTheme.ApplyRoundCorners(row, 10);

                var chk = new CheckBox
                {
                    Checked = task.IsCompleted,
                    Text = $"  [{task.CourseName}] {task.Title} ({task.TargetMinutes} dk)",
                    Location = new Point(10, 6),
                    Width = row.Width - 20,
                    Font = new Font("Segoe UI", 9f, task.IsCompleted ? FontStyle.Strikeout : FontStyle.Regular),
                    ForeColor = task.IsCompleted ? Color.FromArgb(22, 101, 52) : UiTheme.TextMain
                };
                chk.CheckedChanged += (_, _) =>
                {
                    _planner.ToggleTask(_session, task.Id, chk.Checked);
                    RenderDashboard();
                };

                row.Controls.Add(chk);
                pnlTasks.Controls.Add(row);
                ty += 40;
            }
        }
        Controls.Add(pnlTasks);

        // 3. Orta Sağ: Durum Özeti Kartı
        var pnlRightBox = new Panel
        {
            Location = new Point(24 + leftW + 18, 132),
            Size = new Size(rightW, 246),
            BackColor = Color.White
        };
        UiTheme.ApplyRoundCorners(pnlRightBox, 18);

        var lblStatHead = new LabelControl
        {
            Text = "Durum Özeti",
            Location = new Point(20, 16),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblStatHead.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblStatHead.Appearance.ForeColor = UiTheme.NavyDark;
        pnlRightBox.Controls.Add(lblStatHead);

        int sy = 52;
        foreach (var card in summary.Cards)
        {
            var line = new Panel
            {
                Location = new Point(20, sy),
                Size = new Size(rightW - 40, 41),
                BackColor = Color.FromArgb(248, 250, 252)
            };
            UiTheme.ApplyRoundCorners(line, 10);

            var l1 = new Label
            {
                Text = card.Title,
                Location = new Point(12, 11),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = UiTheme.TextMain
            };
            var l2 = new Label
            {
                Text = card.Value,
                Location = new Point(line.Width - 130, 11),
                Size = new Size(118, 20),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(234, 88, 12)
            };
            line.Controls.AddRange(new Control[] { l1, l2 });
            pnlRightBox.Controls.Add(line);
            sy += 46;
        }
        Controls.Add(pnlRightBox);

        // 4. Alt Sol: Deneme Net Gelişimi
        var pnlBottomLeft = new Panel
        {
            Location = new Point(24, 394),
            Size = new Size(leftW, 185),
            BackColor = Color.White
        };
        UiTheme.ApplyRoundCorners(pnlBottomLeft, 18);

        var lblNetHead = new LabelControl
        {
            Text = "Deneme Net Gelişimi",
            Location = new Point(20, 14),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblNetHead.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblNetHead.Appearance.ForeColor = UiTheme.NavyDark;
        pnlBottomLeft.Controls.Add(lblNetHead);

        var examList = _exams.GetResults(_session).Take(4).ToList();
        if (examList.Count == 0)
        {
            var lblNoExam = new LabelControl
            {
                Text = "Henüz deneme kaydı yok. 'Denemelerim' sekmesinden ekleyebilirsiniz.",
                Location = new Point(20, 56)
            };
            lblNoExam.Appearance.ForeColor = UiTheme.TextMuted;
            pnlBottomLeft.Controls.Add(lblNoExam);
        }
        else
        {
            int ey = 48;
            foreach (var ex in examList)
            {
                var lblEx = new LabelControl
                {
                    Text = $"• {ex.ExamDate:dd.MM.yyyy}  |  {ex.ExamName} ({ex.ExamType})  →  {ex.CorrectCount}D {ex.WrongCount}Y  |  Net: {ex.NetScore:F2}",
                    Location = new Point(20, ey)
                };
                lblEx.Appearance.Font = new Font("Segoe UI", 9.5f);
                lblEx.Appearance.ForeColor = UiTheme.TextMain;
                pnlBottomLeft.Controls.Add(lblEx);
                ey += 30;
            }
        }
        Controls.Add(pnlBottomLeft);

        // 5. Alt Sağ: Son Duyurular
        var pnlBottomRight = new Panel
        {
            Location = new Point(24 + leftW + 18, 394),
            Size = new Size(rightW, 185),
            BackColor = Color.White
        };
        UiTheme.ApplyRoundCorners(pnlBottomRight, 18);

        var lblAnnHead = new LabelControl
        {
            Text = "Son Duyurular",
            Location = new Point(20, 14),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblAnnHead.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblAnnHead.Appearance.ForeColor = UiTheme.NavyDark;
        pnlBottomRight.Controls.Add(lblAnnHead);

        var anns = _planner.GetAnnouncements().Take(2).ToList();
        int ay = 48;
        foreach (var a in anns)
        {
            var lblA = new LabelControl
            {
                Text = $"📢 {a.Title}: {a.Content}",
                Location = new Point(20, ay),
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Width = rightW - 40
            };
            lblA.Appearance.Font = new Font("Segoe UI", 9f);
            lblA.Appearance.ForeColor = UiTheme.TextMain;
            pnlBottomRight.Controls.Add(lblA);
            ay = lblA.Bottom + 10;
        }
        Controls.Add(pnlBottomRight);

        ResumeLayout(true);
    }
}
