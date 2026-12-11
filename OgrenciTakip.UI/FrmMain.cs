using DevExpress.XtraEditors;
using OgrenciTakip.Business;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmMain : XtraForm
{
    public bool LoggedOut { get; private set; }

    private const int ExpandedWidth = 236;
    private const int CollapsedWidth = 62;

    private readonly Panel _topBar = new();
    private readonly Panel _sideBar = new();
    private readonly Panel _contentHost = new();
    private readonly FlowLayoutPanel _menuList = new();
    private readonly LabelControl _lblPageTitle = new();
    private readonly LabelControl _lblBrand = new();
    private readonly SimpleButton _btnToggleSidebar = new();
    private readonly SimpleButton _btnSideLogout = new();

    private readonly List<(SimpleButton Button, string Icon, string Title)> _menuItems = new();
    private SimpleButton? _activeButton;
    private Form? _activeView;
    private bool _sidebarExpanded = false; // Videodaki gibi başlangıçta kompakt ikon bar, tıklayınca veya üzerine gelince açılır

    public FrmMain(UserSession session, AppServices services)
    {
        Text = $"Öğrenci Takip Sistemi — {session.FullName} ({session.RoleName})";
        ClientSize = new Size(1220, 720);
        MinimumSize = new Size(960, 600);
        StartPosition = FormStartPosition.CenterScreen;

        // 1. Sol Yan Menü (Koyu Lacivert #162038 + Turuncu Aktif Sekme)
        _sideBar.Dock = DockStyle.Left;
        _sideBar.Width = CollapsedWidth;
        _sideBar.BackColor = Color.FromArgb(22, 32, 56);

        var sideHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.FromArgb(16, 24, 44)
        };

        _btnToggleSidebar.Text = "☰";
        _btnToggleSidebar.SetBounds(11, 10, 40, 36);
        _btnToggleSidebar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        _btnToggleSidebar.Appearance.BackColor = Color.FromArgb(30, 44, 76);
        _btnToggleSidebar.Appearance.ForeColor = Color.White;
        _btnToggleSidebar.Appearance.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        _btnToggleSidebar.Cursor = Cursors.Hand;
        _btnToggleSidebar.Click += (s, e) => SetSidebarExpanded(!_sidebarExpanded);

        _lblBrand.Text = "ÖĞRENCİ TAKİP";
        _lblBrand.Location = new Point(60, 18);
        _lblBrand.Visible = false;
        _lblBrand.Appearance.ForeColor = Color.White;
        _lblBrand.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);

        sideHeader.Controls.AddRange(new Control[] { _btnToggleSidebar, _lblBrand });

        var sideFooter = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 56,
            Padding = new Padding(9, 8, 9, 8),
            BackColor = Color.FromArgb(16, 24, 44)
        };

        _btnSideLogout.Text = "⏻";
        _btnSideLogout.ToolTip = "Çıkış Yap";
        _btnSideLogout.Dock = DockStyle.Fill;
        _btnSideLogout.Cursor = Cursors.Hand;
        _btnSideLogout.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        _btnSideLogout.Appearance.BackColor = Color.FromArgb(185, 48, 48);
        _btnSideLogout.Appearance.ForeColor = Color.White;
        _btnSideLogout.Appearance.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        _btnSideLogout.Click += (s, e) =>
        {
            LoggedOut = true;
            Close();
        };
        sideFooter.Controls.Add(_btnSideLogout);

        _menuList.Dock = DockStyle.Fill;
        _menuList.FlowDirection = FlowDirection.TopDown;
        _menuList.WrapContents = false;
        _menuList.AutoScroll = true;
        _menuList.Padding = new Padding(9, 10, 9, 8);
        _menuList.BackColor = Color.Transparent;

        // Fare sol menünün üzerine gelince otomatik açılsın (videodaki hover davranışı)
        _sideBar.MouseEnter += (s, e) => SetSidebarExpanded(true);
        _menuList.MouseEnter += (s, e) => SetSidebarExpanded(true);

        _sideBar.Controls.Add(_menuList);
        _sideBar.Controls.Add(sideFooter);
        _sideBar.Controls.Add(sideHeader);

        // 2. Üst Bilgi Çubuğu
        _topBar.Dock = DockStyle.Top;
        _topBar.Height = 54;
        _topBar.BackColor = Color.White;
        _topBar.Padding = new Padding(18, 8, 16, 8);

        var topBorder = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(226, 232, 240) };

        _lblPageTitle.Text = "Ana Sayfa";
        _lblPageTitle.Location = new Point(20, 15);
        _lblPageTitle.Appearance.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        _lblPageTitle.Appearance.ForeColor = Color.FromArgb(22, 32, 56);

        var lblUser = new LabelControl
        {
            Text = $"{session.FullName} ({session.RoleName})",
            Dock = DockStyle.Right,
            Padding = new Padding(0, 10, 12, 0)
        };
        lblUser.Appearance.ForeColor = Color.FromArgb(71, 85, 105);
        lblUser.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        _topBar.Controls.Add(_lblPageTitle);
        _topBar.Controls.Add(lblUser);
        _topBar.Controls.Add(topBorder);

        // 3. Ana İçerik Alanı
        _contentHost.Dock = DockStyle.Fill;
        _contentHost.BackColor = Color.FromArgb(244, 246, 250);
        _contentHost.MouseEnter += (s, e) =>
        {
            if (_sidebarExpanded) SetSidebarExpanded(false);
        };

        Controls.Add(_contentHost);
        Controls.Add(_topBar);
        Controls.Add(_sideBar);

        // Tüm roller için ilk sekme: Ana Sayfa
        AddMenuItem("🏠", "Ana Sayfa", () => new FrmHome(services.Dashboard, services.Planner, services.Exams, session, NavigateToTitle));

        if (session.IsAdmin)
        {
            AddMenuItem("👥", "Kullanıcı Yönetimi", () => new FrmUsers(services.Users, services.Auth, session));
            AddMenuItem("🎓", "Öğrenciler", () => new FrmStudents(services.Students, session));
            AddMenuItem("🧭", "Koçlar", () => new FrmCoaches(services.Students, session));
            AddMenuItem("📚", "Dersler ve Konular", () => new FrmCourses(services.Catalog));
            AddMenuItem("📅", "Programım", () => new FrmPlanner(services.Planner, services.Catalog, services.Students, session));
            AddMenuItem("📊", "Deneme Sonuçları", () => new FrmExams(services.Exams, session));
            AddMenuItem("💬", "Koçluk ve Duyurular", () => new FrmCoachingAndAnnouncements(services.Planner, services.Students, session));
            AddMenuItem("⚙️", "Ayarlar", () => new FrmSettings(services.Planner, services.Auth, session));
        }
        else if (session.IsCoach)
        {
            AddMenuItem("🎓", "Öğrencilerim", () => new FrmStudents(services.Students, session));
            AddMenuItem("📅", "Programım", () => new FrmPlanner(services.Planner, services.Catalog, services.Students, session));
            AddMenuItem("📚", "Dersler ve Konular", () => new FrmCourses(services.Catalog));
            AddMenuItem("📊", "Deneme Sonuçları", () => new FrmExams(services.Exams, session));
            AddMenuItem("💬", "Koçluk ve Duyurular", () => new FrmCoachingAndAnnouncements(services.Planner, services.Students, session));
            AddMenuItem("⚙️", "Ayarlar", () => new FrmSettings(services.Planner, services.Auth, session));
        }
        else if (session.IsStudent)
        {
            AddMenuItem("🤖", "AI Soru Üret ve Çöz", () => new FrmAiQuiz(services.Catalog, services.AiQuiz, session));
            AddMenuItem("📘", "Konu İlerlemesi", () => new FrmTopicProgress(services.Planner, session));
            AddMenuItem("📅", "Programım", () => new FrmPlanner(services.Planner, services.Catalog, services.Students, session));
            AddMenuItem("⏱️", "Günlük Soru Takibi", () => new FrmStudy(services.Catalog, services.Study, session));
            AddMenuItem("📊", "Denemelerim", () => new FrmExams(services.Exams, session));
            AddMenuItem("📕", "Hata Defteri", () => new FrmMistakes(services.Planner, session));
            AddMenuItem("⏳", "Pomodoro", () => new FrmPomodoro(services.Catalog, services.Study, session));
            AddMenuItem("💬", "Koçluk ve Duyurular", () => new FrmCoachingAndAnnouncements(services.Planner, services.Students, session));
            AddMenuItem("⚙️", "Ayarlar", () => new FrmSettings(services.Planner, services.Auth, session));
        }

        // Giriş yapıldığında doğrudan Ana Sayfa açılır
        if (_menuItems.Count > 0)
            _menuItems[0].Button.PerformClick();
    }

    private void AddMenuItem(string icon, string title, Func<Form> factory)
    {
        var btn = new SimpleButton
        {
            Text = $" {icon}",
            ToolTip = title,
            Width = CollapsedWidth - 18,
            Height = 40,
            Margin = new Padding(0, 0, 0, 5),
            Cursor = Cursors.Hand
        };
        btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        btn.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        StyleMenuButton(btn, active: false);

        btn.MouseEnter += (s, e) => SetSidebarExpanded(true);
        btn.Click += (s, e) => OpenSection(btn, title, factory);

        _menuItems.Add((btn, icon, title));
        _menuList.Controls.Add(btn);
    }

    private void NavigateToTitle(string title)
    {
        var match = _menuItems.FirstOrDefault(m => m.Title == title);
        match.Button?.PerformClick();
    }

    private void SetSidebarExpanded(bool expanded)
    {
        if (_sidebarExpanded == expanded) return;
        _sidebarExpanded = expanded;
        _sideBar.Width = _sidebarExpanded ? ExpandedWidth : CollapsedWidth;
        _lblBrand.Visible = _sidebarExpanded;
        _btnSideLogout.Text = _sidebarExpanded ? "⏻   Çıkış Yap" : "⏻";

        foreach (var (btn, icon, title) in _menuItems)
        {
            btn.Width = (_sidebarExpanded ? ExpandedWidth : CollapsedWidth) - 18;
            btn.Text = _sidebarExpanded ? $"  {icon}   {title}" : $" {icon}";
            btn.ToolTip = _sidebarExpanded ? string.Empty : title;
            btn.Appearance.TextOptions.HAlignment = _sidebarExpanded
                ? DevExpress.Utils.HorzAlignment.Near
                : DevExpress.Utils.HorzAlignment.Center;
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
            ApplySoftStyleRecursive(next);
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
            btn.Appearance.BackColor = Color.FromArgb(249, 115, 22);
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        }
        else
        {
            btn.Appearance.BackColor = Color.FromArgb(22, 32, 56);
            btn.Appearance.ForeColor = Color.FromArgb(203, 213, 225);
            btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        }
    }

    private static void ApplySoftStyleRecursive(Control root)
    {
        foreach (Control c in root.Controls)
        {
            if (c is DevExpress.XtraGrid.GridControl grid && grid.MainView is DevExpress.XtraGrid.Views.Grid.GridView view)
                UiTheme.StyleGrid(grid, view);
            if (c.HasChildren)
                ApplySoftStyleRecursive(c);
        }
    }
}
