using DevExpress.XtraEditors;
using OgrenciTakip.Business;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmMain : XtraForm
{
    public bool LoggedOut { get; private set; }

    private readonly Panel _navBar = new();
    private readonly Panel _contentHost = new();
    private readonly List<SimpleButton> _navButtons = new();
    private Form? _activeView;

    public FrmMain(UserSession session, AppServices services)
    {
        Text = $"Öğrenci Takip Sistemi — {session.FullName} ({session.RoleName})";
        ClientSize = new Size(1120, 680);
        MinimumSize = new Size(920, 560);
        StartPosition = FormStartPosition.CenterScreen;

        // Üst modern navigasyon şeridi
        _navBar.Dock = DockStyle.Top;
        _navBar.Height = 54;
        _navBar.BackColor = Color.FromArgb(24, 42, 74);
        _navBar.Padding = new Padding(12, 8, 12, 8);

        // Sağ tarafta kullanıcı bilgisi ve işlem butonları
        var pnlRight = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 2, 0, 0)
        };

        var lblUser = new LabelControl
        {
            Text = $"{session.FullName} ({session.RoleName})",
            Margin = new Padding(0, 8, 12, 0)
        };
        lblUser.Appearance.ForeColor = Color.FromArgb(215, 228, 248);
        lblUser.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        var btnPass = CreateHeaderActionButton("Parola Değiştir", Color.FromArgb(46, 74, 122));
        btnPass.Click += (s, e) =>
        {
            using var form = new FrmChangePassword(services.Auth, session);
            form.ShowDialog(this);
        };

        var btnLogout = CreateHeaderActionButton("Çıkış Yap", Color.FromArgb(185, 55, 55));
        btnLogout.Click += (s, e) =>
        {
            LoggedOut = true;
            Close();
        };

        pnlRight.Controls.AddRange(new Control[] { lblUser, btnPass, btnLogout });

        // Sol tarafta sekme butonları
        var pnlTabs = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        _navBar.Controls.Add(pnlTabs);
        _navBar.Controls.Add(pnlRight);

        _contentHost.Dock = DockStyle.Fill;
        _contentHost.BackColor = Color.FromArgb(245, 247, 250);

        Controls.Add(_contentHost);
        Controls.Add(_navBar);

        // Role göre sekmeleri oluştur ve ilk sekmeyi otomatik aç
        if (session.IsAdmin)
        {
            AddTab(pnlTabs, "Kullanıcı Yönetimi", () => new FrmUsers(services.Users, services.Auth, session));
            AddTab(pnlTabs, "Öğrenciler", () => new FrmStudents(services.Students, session));
            AddTab(pnlTabs, "Koçlar", () => new FrmCoaches(services.Students, session));
            AddTab(pnlTabs, "Dersler ve Konular", () => new FrmCourses(services.Catalog));
        }
        else if (session.IsCoach)
        {
            AddTab(pnlTabs, "Öğrencilerim", () => new FrmStudents(services.Students, session));
            AddTab(pnlTabs, "Dersler ve Konular", () => new FrmCourses(services.Catalog));
        }
        else if (session.IsStudent)
        {
            AddTab(pnlTabs, "Çalışmalarım", () => new FrmStudy(services.Catalog, services.Study, session));
            AddTab(pnlTabs, "AI Soru Üret ve Çöz", () => new FrmAiQuiz(services.Catalog, services.AiQuiz, session));
        }

        if (_navButtons.Count > 0)
            _navButtons[0].PerformClick();
    }

    private void AddTab(FlowLayoutPanel container, string title, Func<Form> factory)
    {
        var btn = new SimpleButton
        {
            Text = title,
            Height = 36,
            Width = Math.Max(135, TextRenderer.MeasureText(title, new Font("Segoe UI", 9.5f, FontStyle.Bold)).Width + 28),
            Margin = new Padding(0, 1, 6, 0),
            Cursor = Cursors.Hand
        };
        btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        StyleTab(btn, active: false);

        btn.Click += (s, e) => OpenSection(btn, factory);
        _navButtons.Add(btn);
        container.Controls.Add(btn);
    }

    private void OpenSection(SimpleButton activeBtn, Func<Form> factory)
    {
        try
        {
            var next = factory();

            foreach (var b in _navButtons)
                StyleTab(b, b == activeBtn);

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

    private static void StyleTab(SimpleButton btn, bool active)
    {
        if (active)
        {
            btn.Appearance.BackColor = Color.FromArgb(245, 247, 250);
            btn.Appearance.ForeColor = Color.FromArgb(24, 42, 74);
            btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        }
        else
        {
            btn.Appearance.BackColor = Color.FromArgb(38, 63, 107);
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        }
    }

    private static SimpleButton CreateHeaderActionButton(string text, Color backColor)
    {
        var btn = new SimpleButton
        {
            Text = text,
            Height = 32,
            Width = TextRenderer.MeasureText(text, new Font("Segoe UI", 9f)).Width + 24,
            Margin = new Padding(4, 1, 0, 0),
            Cursor = Cursors.Hand
        };
        btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        btn.Appearance.BackColor = backColor;
        btn.Appearance.ForeColor = Color.White;
        btn.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        return btn;
    }
}

