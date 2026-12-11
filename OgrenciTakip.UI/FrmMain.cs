using DevExpress.XtraEditors;
using OgrenciTakip.Business;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmMain : XtraForm
{
    public bool LoggedOut { get; private set; }

    private const int ExpandedWidth = 232;
    private const int CollapsedWidth = 58;

    private readonly Panel _topBar = new();
    private readonly Panel _sideBar = new();
    private readonly Panel _contentHost = new();
    private readonly FlowLayoutPanel _menuList = new();
    private readonly LabelControl _lblPageTitle = new();
    private readonly LabelControl _lblBrand = new();
    private readonly SimpleButton _btnToggleSidebar = new();

    private readonly List<(SimpleButton Button, string Icon, string Title)> _menuItems = new();
    private SimpleButton? _activeButton;
    private Form? _activeView;
    private bool _sidebarExpanded = true;

    public FrmMain(UserSession session, AppServices services)
    {
        Text = $"Öğrenci Takip Sistemi — {session.FullName} ({session.RoleName})";
        ClientSize = new Size(1180, 700);
        MinimumSize = new Size(940, 580);
        StartPosition = FormStartPosition.CenterScreen;

        // 1. Sol açılır-kapanır yan menü
        _sideBar.Dock = DockStyle.Left;
        _sideBar.Width = ExpandedWidth;
        _sideBar.BackColor = Color.FromArgb(20, 35, 62);

        var sideHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 54,
            BackColor = Color.FromArgb(15, 27, 49)
        };

        _btnToggleSidebar.Text = "☰";
        _btnToggleSidebar.SetBounds(9, 9, 40, 36);
        _btnToggleSidebar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        _btnToggleSidebar.Appearance.BackColor = Color.FromArgb(32, 54, 92);
        _btnToggleSidebar.Appearance.ForeColor = Color.White;
        _btnToggleSidebar.Appearance.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        _btnToggleSidebar.Cursor = Cursors.Hand;
        _btnToggleSidebar.Click += (s, e) => ToggleSidebar();

        _lblBrand.Text = "ÖĞRENCİ TAKİP";
        _lblBrand.Location = new Point(58, 17);
        _lblBrand.Appearance.ForeColor = Color.White;
        _lblBrand.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);

        sideHeader.Controls.AddRange(new Control[] { _btnToggleSidebar, _lblBrand });

        // Sol menü alt kısmı: Çıkış butonu
        var sideFooter = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 56,
            Padding = new Padding(8, 8, 8, 8),
            BackColor = Color.FromArgb(15, 27, 49)
        };

        var btnSideLogout = new SimpleButton
        {
            Text = "⏻   Çıkış Yap",
            Dock = DockStyle.Fill,
            Cursor = Cursors.Hand
        };
        btnSideLogout.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        btnSideLogout.Appearance.BackColor = Color.FromArgb(175, 50, 50);
        btnSideLogout.Appearance.ForeColor = Color.White;
        btnSideLogout.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnSideLogout.Click += (s, e) =>
        {
            LoggedOut = true;
            Close();
        };
        sideFooter.Controls.Add(btnSideLogout);

        // Sol menü orta kısım: Sayfa geçiş butonları
        _menuList.Dock = DockStyle.Fill;
        _menuList.FlowDirection = FlowDirection.TopDown;
        _menuList.WrapContents = false;
        _menuList.AutoScroll = true;
        _menuList.Padding = new Padding(8, 12, 8, 8);
        _menuList.BackColor = Color.Transparent;

        _sideBar.Controls.Add(_menuList);
        _sideBar.Controls.Add(sideFooter);
        _sideBar.Controls.Add(sideHeader);

        // 2. Üst bilgi şeridi (Aktif sayfa başlığı + kullanıcı bilgisi)
        _topBar.Dock = DockStyle.Top;
        _topBar.Height = 54;
        _topBar.BackColor = Color.White;
        _topBar.Padding = new Padding(18, 8, 16, 8);

        var topBorder = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(222, 227, 235) };

        _lblPageTitle.Text = "Anasayfa";
        _lblPageTitle.Location = new Point(20, 15);
        _lblPageTitle.Appearance.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        _lblPageTitle.Appearance.ForeColor = Color.FromArgb(24, 42, 74);

        var pnlRight = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 3, 0, 0)
        };

        var lblUser = new LabelControl
        {
            Text = $"{session.FullName} ({session.RoleName})",
            Margin = new Padding(0, 7, 12, 0)
        };
        lblUser.Appearance.ForeColor = Color.FromArgb(55, 65, 81);
        lblUser.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        var btnPass = new SimpleButton
        {
            Text = "Parola Değiştir",
            Height = 32,
            Width = 122,
            Cursor = Cursors.Hand
        };
        btnPass.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        btnPass.Appearance.BackColor = Color.FromArgb(234, 239, 247);
        btnPass.Appearance.ForeColor = Color.FromArgb(24, 42, 74);
        btnPass.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnPass.Click += (s, e) =>
        {
            using var form = new FrmChangePassword(services.Auth, session);
            form.ShowDialog(this);
        };

        pnlRight.Controls.AddRange(new Control[] { lblUser, btnPass });
        _topBar.Controls.Add(_lblPageTitle);
        _topBar.Controls.Add(pnlRight);
        _topBar.Controls.Add(topBorder);

        // 3. Ana içerik alanı
        _contentHost.Dock = DockStyle.Fill;
        _contentHost.BackColor = Color.FromArgb(245, 247, 250);

        Controls.Add(_contentHost);
        Controls.Add(_topBar);
        Controls.Add(_sideBar);

        // Role göre sol menü öğelerini oluştur (Hepsinde ilk sırada Anasayfa var)
        AddMenuItem("🏠", "Anasayfa", () => new FrmHome(services.Dashboard, session, NavigateToTitle));

        if (session.IsAdmin)
        {
            AddMenuItem("👥", "Kullanıcı Yönetimi", () => new FrmUsers(services.Users, services.Auth, session));
            AddMenuItem("🎓", "Öğrenciler", () => new FrmStudents(services.Students, session));
            AddMenuItem("🧭", "Koçlar", () => new FrmCoaches(services.Students, session));
            AddMenuItem("📚", "Dersler ve Konular", () => new FrmCourses(services.Catalog)); AddMenuItem("📊", "Deneme Sonuçları", () => new FrmExams(services.Exams, session));
        }
        else if (session.IsCoach)
        {
            AddMenuItem("🎓", "Öğrencilerim", () => new FrmStudents(services.Students, session));
            AddMenuItem("📚", "Dersler ve Konular", () => new FrmCourses(services.Catalog)); AddMenuItem("📊", "Deneme Sonuçları", () => new FrmExams(services.Exams, session));
        }
        else if (session.IsStudent)
        {
            AddMenuItem("⏱️", "Çalışmalarım", () => new FrmStudy(services.Catalog, services.Study, session));
            AddMenuItem("📊", "Denemelerim", () => new FrmExams(services.Exams, session)); AddMenuItem("🤖", "AI Soru Üret ve Çöz", () => new FrmAiQuiz(services.Catalog, services.AiQuiz, session));
        }

        // İlk açılışta Anasayfa'yı aç
        if (_menuItems.Count > 0)
            _menuItems[0].Button.PerformClick();
    }

    private void AddMenuItem(string icon, string title, Func<Form> factory)
    {
        var btn = new SimpleButton
        {
            Text = $"  {icon}   {title}",
            Width = ExpandedWidth - 16,
            Height = 42,
            Margin = new Padding(0, 0, 0, 6),
            Cursor = Cursors.Hand
        };
        btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        btn.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
        StyleMenuButton(btn, active: false);

        btn.Click += (s, e) => OpenSection(btn, title, factory);
        _menuItems.Add((btn, icon, title));
        _menuList.Controls.Add(btn);
    }

    private void NavigateToTitle(string title)
    {
        var match = _menuItems.FirstOrDefault(m => m.Title == title);
        match.Button?.PerformClick();
    }

    private void ToggleSidebar()
    {
        _sidebarExpanded = !_sidebarExpanded;
        _sideBar.Width = _sidebarExpanded ? ExpandedWidth : CollapsedWidth;
        _lblBrand.Visible = _sidebarExpanded;

        foreach (var (btn, icon, title) in _menuItems)
        {
            btn.Width = (_sidebarExpanded ? ExpandedWidth : CollapsedWidth) - 16;
            btn.Text = _sidebarExpanded ? $"  {icon}   {title}" : $" {icon}";
            btn.ToolTip = _sidebarExpanded ? string.Empty : title;
        }
    }

    private void OpenSection(SimpleButton activeBtn, string title, Func<Form> factory)
    {
        try
        {
            var next = factory();

            _activeButton = activeBtn;
            _lblPageTitle.Text = title;

            foreach (var (btn, _, _) in _menuItems)
                StyleMenuButton(btn, btn == activeBtn);

            if (_activeView is not null)
            {
                _contentHost.Controls.Remove(_activeView);
                _activeView.Dispose();
                _activeView = null;
            }

            next.TopLevel = false;
            next.FormBorderStyle = FormBorderStyle.None;
            next.Dock = DockStyle.Fill;
            _contentHost.Controls.Add(next);
            _activeView = next;
            next.Show();
        }
        catch (UnauthorizedAccessException ex)
        {
            XtraMessageBox.Show(ex.Message, "Yetki", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Bölüm açılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void StyleMenuButton(SimpleButton btn, bool active)
    {
        if (active)
        {
            btn.Appearance.BackColor = Color.FromArgb(30, 100, 200);
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        }
        else
        {
            btn.Appearance.BackColor = Color.FromArgb(20, 35, 62);
            btn.Appearance.ForeColor = Color.FromArgb(205, 218, 238);
            btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        }
    }
}

