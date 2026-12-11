using DevExpress.XtraEditors;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmHome : XtraForm
{
    private readonly IDashboardService _dashboard;
    private readonly UserSession _session;
    private readonly Action<string> _navigate;

    public FrmHome(IDashboardService dashboard, UserSession session, Action<string> navigate)
    {
        _dashboard = dashboard;
        _session = session;
        _navigate = navigate;

        Text = "Anasayfa";
        BackColor = Color.FromArgb(245, 247, 250);
        AutoScroll = true;

        Load += (s, e) => RenderDashboard();
    }

    private void RenderDashboard()
    {
        Controls.Clear();
        var summary = _dashboard.GetSummary(_session);

        // Üst karşılama bandı
        var banner = new PanelControl
        {
            Location = new Point(24, 20),
            Size = new Size(Math.Max(780, ClientSize.Width - 48), 96),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        banner.Appearance.BackColor = Color.White;
        banner.Appearance.Options.UseBackColor = true;

        var lblHead = new LabelControl
        {
            Text = summary.Headline,
            Location = new Point(20, 18),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblHead.Appearance.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        lblHead.Appearance.ForeColor = Color.FromArgb(24, 42, 74);

        var lblSub = new LabelControl
        {
            Text = summary.Subheadline,
            Location = new Point(22, 54),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblSub.Appearance.Font = new Font("Segoe UI", 10);
        lblSub.Appearance.ForeColor = Color.DimGray;

        banner.Controls.AddRange(new Control[] { lblHead, lblSub });
        Controls.Add(banner);

        // İstatistik kartları
        var flowCards = new FlowLayoutPanel
        {
            Location = new Point(24, 132),
            Size = new Size(Math.Max(780, ClientSize.Width - 48), 150),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = Color.Transparent
        };

        Color[] accents =
        {
            Color.FromArgb(30, 100, 200),
            Color.FromArgb(22, 145, 105),
            Color.FromArgb(135, 75, 195),
            Color.FromArgb(215, 115, 25)
        };

        for (int i = 0; i < summary.Cards.Count; i++)
        {
            var c = summary.Cards[i];
            Color accent = accents[i % accents.Length];

            var card = new PanelControl
            {
                Size = new Size(210, 128),
                Margin = new Padding(0, 0, 16, 12)
            };
            card.Appearance.BackColor = Color.White;
            card.Appearance.Options.UseBackColor = true;

            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = accent
            };

            var lblCardTitle = new LabelControl
            {
                Text = c.Title,
                Location = new Point(14, 16),
                AutoSizeMode = LabelAutoSizeMode.Horizontal
            };
            lblCardTitle.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblCardTitle.Appearance.ForeColor = Color.DimGray;

            var lblCardValue = new LabelControl
            {
                Text = c.Value,
                Location = new Point(14, 44),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(182, 34)
            };
            lblCardValue.Appearance.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblCardValue.Appearance.ForeColor = accent;

            var lblCardSub = new LabelControl
            {
                Text = c.Subtitle,
                Location = new Point(14, 88),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(182, 24)
            };
            lblCardSub.Appearance.Font = new Font("Segoe UI", 8.5f);
            lblCardSub.Appearance.ForeColor = Color.Gray;

            card.Controls.AddRange(new Control[] { lblCardSub, lblCardValue, lblCardTitle, topBar });
            flowCards.Controls.Add(card);
        }
        Controls.Add(flowCards);

        // Hızlı işlemler bölümü
        var lblQuick = new LabelControl
        {
            Text = "Hızlı Erişim",
            Location = new Point(26, 292),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblQuick.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblQuick.Appearance.ForeColor = Color.FromArgb(24, 42, 74);
        Controls.Add(lblQuick);

        var flowQuick = new FlowLayoutPanel
        {
            Location = new Point(24, 324),
            Size = new Size(Math.Max(780, ClientSize.Width - 48), 70),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = Color.Transparent
        };

        if (_session.IsAdmin)
        {
            AddQuickButton(flowQuick, "Kullanıcı Yönetimi", "Kullanıcı Yönetimi");
            AddQuickButton(flowQuick, "Öğrenci Listesi & Koç Ata", "Öğrenciler");
            AddQuickButton(flowQuick, "Ders ve Konu Ekle", "Dersler ve Konular");
        }
        else if (_session.IsCoach)
        {
            AddQuickButton(flowQuick, "Öğrencilerimi Görüntüle", "Öğrencilerim");
            AddQuickButton(flowQuick, "Dersler ve Konular", "Dersler ve Konular");
        }
        else if (_session.IsStudent)
        {
            AddQuickButton(flowQuick, "Yeni Çalışma Kaydı Gir", "Çalışmalarım");
            AddQuickButton(flowQuick, "AI ile Soru Üret ve Çöz", "AI Soru Üret ve Çöz");
        }

        Controls.Add(flowQuick);
    }

    private void AddQuickButton(FlowLayoutPanel panel, string text, string targetMenuTitle)
    {
        var btn = new SimpleButton
        {
            Text = text,
            Size = new Size(210, 42),
            Margin = new Padding(0, 0, 14, 0),
            Cursor = Cursors.Hand
        };
        btn.Appearance.BackColor = Color.FromArgb(30, 100, 200);
        btn.Appearance.ForeColor = Color.White;
        btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btn.Click += (s, e) => _navigate(targetMenuTitle);
        panel.Controls.Add(btn);
    }
}

