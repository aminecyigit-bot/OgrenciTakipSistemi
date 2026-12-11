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
        BackColor = Color.FromArgb(244, 246, 250);
        AutoScroll = true;

        Load += (s, e) => RenderDashboard();
    }

    private void RenderDashboard()
    {
        Controls.Clear();
        var summary = _dashboard.GetSummary(_session);
        int width = Math.Max(820, ClientSize.Width - 48);

        // 1. Üst Karşılama & Sağ Üst Oval Sayaç Rozetleri (Videodaki stil)
        var banner = new PanelControl
        {
            Location = new Point(24, 18),
            Size = new Size(width, 94),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        banner.Appearance.BackColor = Color.White;
        banner.Appearance.Options.UseBackColor = true;

        string greeting = DateTime.Now.Hour < 12 ? "Günaydın" : (DateTime.Now.Hour < 18 ? "İyi Günler" : "İyi Akşamlar");
        var lblHead = new LabelControl
        {
            Text = $"{greeting}, {_session.FullName}!",
            Location = new Point(22, 18),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblHead.Appearance.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        lblHead.Appearance.ForeColor = Color.FromArgb(22, 32, 56);

        var lblSub = new LabelControl
        {
            Text = $"{DateTime.Today:dd MMMM yyyy dddd}   •   {summary.Subheadline}",
            Location = new Point(24, 54),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblSub.Appearance.Font = new Font("Segoe UI", 9.5f);
        lblSub.Appearance.ForeColor = Color.DimGray;

        banner.Controls.AddRange(new Control[] { lblHead, lblSub });

        // Sağ tarafta koyu lacivert özet rozetleri
        int badgeX = width - 350;
        for (int i = 0; i < Math.Min(3, summary.Cards.Count); i++)
        {
            var c = summary.Cards[i];
            var badge = new Panel
            {
                Location = new Point(badgeX + (i * 112), 16),
                Size = new Size(104, 62),
                BackColor = Color.FromArgb(22, 32, 56)
            };

            var lblVal = new Label
            {
                Text = c.Value,
                Dock = DockStyle.Top,
                Height = 36,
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

        // 2. Orta Sol: Bugünün Görevleri / Sistem Durumu + Orta Sağ: Özet Kartlar
        int leftW = (int)(width * 0.62);
        int rightW = width - leftW - 18;

        var pnlTasks = new PanelControl
        {
            Location = new Point(24, 128),
            Size = new Size(leftW, 240)
        };
        pnlTasks.Appearance.BackColor = Color.White;
        pnlTasks.Appearance.Options.UseBackColor = true;

        var tasks = _planner.GetTasks(_session);
        int doneCount = tasks.Count(t => t.IsCompleted);
        int pct = tasks.Count == 0 ? 0 : (int)Math.Round(100.0 * doneCount / tasks.Count);

        var lblTaskHead = new LabelControl
        {
            Text = _session.IsStudent ? "Bugünün Görevleri ve Ödevler" : "Atanan Öğrenci Görevleri",
            Location = new Point(18, 16),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblTaskHead.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblTaskHead.Appearance.ForeColor = Color.FromArgb(22, 32, 56);

        var btnAllProgram = new SimpleButton { Text = "Tüm Program →" };
        btnAllProgram.SetBounds(leftW - 138, 12, 122, 28);
        btnAllProgram.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        btnAllProgram.Appearance.BackColor = Color.FromArgb(255, 247, 237);
        btnAllProgram.Appearance.ForeColor = Color.FromArgb(234, 88, 12);
        btnAllProgram.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        btnAllProgram.Click += (s, e) => _navigate("Programım");

        var lblPct = new LabelControl
        {
            Text = $"{doneCount}/{tasks.Count} tamamlandı   (%{pct})",
            Location = new Point(18, 46),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblPct.Appearance.ForeColor = Color.FromArgb(22, 163, 74);
        lblPct.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

        pnlTasks.Controls.AddRange(new Control[] { lblTaskHead, btnAllProgram, lblPct });

        int ty = 76;
        if (tasks.Count == 0)
        {
            var empty = new LabelControl
            {
                Text = "Henüz görev eklenmemiş. 'Tüm Program' sekmesinden yeni görev ekleyebilirsiniz.",
                Location = new Point(18, 86)
            };
            empty.Appearance.ForeColor = Color.Gray;
            pnlTasks.Controls.Add(empty);
        }
        else
        {
            foreach (var t in tasks.Take(4))
            {
                var task = t;
                var row = new Panel
                {
                    Location = new Point(18, ty),
                    Size = new Size(leftW - 36, 34),
                    BackColor = task.IsCompleted ? Color.FromArgb(240, 253, 244) : Color.FromArgb(248, 250, 252)
                };

                var chk = new CheckBox
                {
                    Checked = task.IsCompleted,
                    Text = $"  [{task.CourseName}] {task.Title} ({task.TargetMinutes} dk)",
                    Location = new Point(10, 6),
                    Width = row.Width - 20,
                    Font = new Font("Segoe UI", 9f, task.IsCompleted ? FontStyle.Strikeout : FontStyle.Regular),
                    ForeColor = task.IsCompleted ? Color.FromArgb(22, 101, 52) : Color.FromArgb(30, 41, 59)
                };
                chk.CheckedChanged += (s, e) =>
                {
                    _planner.ToggleTask(_session, task.Id, chk.Checked);
                    RenderDashboard();
                };

                row.Controls.Add(chk);
                pnlTasks.Controls.Add(row);
                ty += 39;
            }
        }
        Controls.Add(pnlTasks);

        // Orta Sağ: İstatistik & Duyuru Özeti
        var pnlRightBox = new PanelControl
        {
            Location = new Point(24 + leftW + 18, 128),
            Size = new Size(rightW, 240)
        };
        pnlRightBox.Appearance.BackColor = Color.White;
        pnlRightBox.Appearance.Options.UseBackColor = true;

        var lblStatHead = new LabelControl
        {
            Text = "Durum Özeti",
            Location = new Point(18, 16),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblStatHead.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblStatHead.Appearance.ForeColor = Color.FromArgb(22, 32, 56);
        pnlRightBox.Controls.Add(lblStatHead);

        int sy = 50;
        foreach (var card in summary.Cards)
        {
            var line = new Panel
            {
                Location = new Point(18, sy),
                Size = new Size(rightW - 36, 40),
                BackColor = Color.FromArgb(248, 250, 252)
            };
            var l1 = new Label
            {
                Text = card.Title,
                Location = new Point(10, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };
            var l2 = new Label
            {
                Text = card.Value,
                Location = new Point(line.Width - 115, 10),
                Size = new Size(105, 20),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(234, 88, 12)
            };
            line.Controls.AddRange(new Control[] { l1, l2 });
            pnlRightBox.Controls.Add(line);
            sy += 45;
        }
        Controls.Add(pnlRightBox);

        // 3. Alt Satır: Net Gelişimi & Duyurular / Ders İlerlemesi
        var pnlBottomLeft = new PanelControl
        {
            Location = new Point(24, 384),
            Size = new Size(leftW, 185)
        };
        pnlBottomLeft.Appearance.BackColor = Color.White;
        pnlBottomLeft.Appearance.Options.UseBackColor = true;

        var lblNetHead = new LabelControl
        {
            Text = "Deneme Net Gelişimi",
            Location = new Point(18, 14),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblNetHead.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblNetHead.Appearance.ForeColor = Color.FromArgb(22, 32, 56);
        pnlBottomLeft.Controls.Add(lblNetHead);

        var examList = _exams.GetResults(_session).Take(4).ToList();
        if (examList.Count == 0)
        {
            var lblNoExam = new LabelControl
            {
                Text = "Henüz deneme kaydı yok. 'Denemelerim' sekmesinden ekleyebilirsiniz.",
                Location = new Point(18, 56)
            };
            lblNoExam.Appearance.ForeColor = Color.Gray;
            pnlBottomLeft.Controls.Add(lblNoExam);
        }
        else
        {
            int ey = 46;
            foreach (var ex in examList)
            {
                var lblEx = new LabelControl
                {
                    Text = $"• {ex.ExamDate:dd.MM.yyyy}  |  {ex.ExamName} ({ex.ExamType})  →  {ex.CorrectCount}D {ex.WrongCount}Y  |  Net: {ex.NetScore:F2}",
                    Location = new Point(18, ey)
                };
                lblEx.Appearance.Font = new Font("Segoe UI", 9.5f);
                lblEx.Appearance.ForeColor = Color.FromArgb(30, 41, 59);
                pnlBottomLeft.Controls.Add(lblEx);
                ey += 30;
            }
        }
        Controls.Add(pnlBottomLeft);

        var pnlBottomRight = new PanelControl
        {
            Location = new Point(24 + leftW + 18, 384),
            Size = new Size(rightW, 185)
        };
        pnlBottomRight.Appearance.BackColor = Color.White;
        pnlBottomRight.Appearance.Options.UseBackColor = true;

        var lblAnnHead = new LabelControl
        {
            Text = "Son Duyurular",
            Location = new Point(18, 14),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblAnnHead.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblAnnHead.Appearance.ForeColor = Color.FromArgb(22, 32, 56);
        pnlBottomRight.Controls.Add(lblAnnHead);

        var anns = _planner.GetAnnouncements().Take(2).ToList();
        int ay = 46;
        foreach (var a in anns)
        {
            var lblA = new LabelControl
            {
                Text = $"📢 {a.Title}: {a.Content}",
                Location = new Point(18, ay),
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Width = rightW - 36
            };
            lblA.Appearance.Font = new Font("Segoe UI", 9f);
            lblA.Appearance.ForeColor = Color.FromArgb(51, 65, 85);
            pnlBottomRight.Controls.Add(lblA);
            ay = lblA.Bottom + 10;
        }
        Controls.Add(pnlBottomRight);
    }
}
