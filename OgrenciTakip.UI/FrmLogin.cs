using DevExpress.XtraEditors;
using OgrenciTakip.Business;
using OgrenciTakip.Business.Services;
using OgrenciTakip.Data.Entities;

namespace OgrenciTakip.UI;

public class FrmLogin : XtraForm
{
    public UserSession? Session { get; private set; }

    private readonly IAuthService _auth;

    private readonly Panel _cardRoot = new();
    private readonly Panel _roleBar = new();
    private readonly Panel _formCard = new();
    private readonly Panel _studentModeBar = new();

    private readonly SimpleButton _btnRoleStudent = new();
    private readonly SimpleButton _btnRoleCoach = new();
    private readonly SimpleButton _btnRoleAdmin = new();

    private readonly SimpleButton _btnStudentByNo = new();
    private readonly SimpleButton _btnStudentByMail = new();

    private readonly LabelControl _lblRoleHint = new();
    private readonly LabelControl _lblIdentifier = new();
    private readonly TextEdit _txtIdentifier = new();
    private readonly TextEdit _txtPassword = new();
    private readonly SimpleButton _btnLogin = new();
    private readonly SimpleButton _btnFillDemo = new();

    private UserRole _selectedRole = UserRole.Student;
    private bool _studentLoginWithNumber = true;

    public FrmLogin(IAuthService auth)
    {
        _auth = auth;

        Text = Branding.AppName + " — Giriş";
        Icon = Branding.AppIcon;
        ClientSize = new Size(490, 595);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(234, 239, 247);

        // Ana beyaz oval kapsayıcı kart
        _cardRoot.SetBounds(24, 20, 442, 555);
        _cardRoot.BackColor = Color.White;
        UiTheme.ApplyRoundCorners(_cardRoot, 22);

        var lblBrand = new LabelControl
        {
            Text = Branding.AppName,
            Location = new Point(80, 18),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblBrand.Appearance.Font = new Font("Segoe UI", 17, FontStyle.Bold);
        lblBrand.Appearance.ForeColor = UiTheme.NavyDark;

        var lblSub = new LabelControl
        {
            Text = Branding.Tagline,
            Location = new Point(82, 54),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblSub.Appearance.Font = new Font("Segoe UI", 9.5f);
        lblSub.Appearance.ForeColor = UiTheme.TextMuted;

        // 1. Rol Seçim Çubuğu (Öğrenci / Koç / Yönetici)
        _roleBar.SetBounds(26, 92, 390, 48);
        _roleBar.BackColor = Color.FromArgb(241, 242, 250);
        _roleBar.Padding = new Padding(4);
        UiTheme.ApplyRoundCorners(_roleBar, 16);

        SetupRoleTab(_btnRoleStudent, "🎓 Öğrenci", 4, UserRole.Student);
        SetupRoleTab(_btnRoleCoach, "🧭 Koç", 132, UserRole.Coach);
        SetupRoleTab(_btnRoleAdmin, "🛡️ Yönetici", 260, UserRole.Admin);
        _roleBar.Controls.AddRange(new Control[] { _btnRoleStudent, _btnRoleCoach, _btnRoleAdmin });

        // 2. Seçili role göre renklenen oval giriş kartı
        _formCard.SetBounds(26, 152, 390, 315);
        UiTheme.ApplyRoundCorners(_formCard, 20);

        _lblRoleHint.Location = new Point(20, 16);
        _lblRoleHint.AutoSizeMode = LabelAutoSizeMode.Horizontal;
        _lblRoleHint.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        // Öğrenciye özel alt geçiş (Öğrenci No ile Giriş / E-posta ile Giriş)
        _studentModeBar.SetBounds(20, 46, 350, 38);
        _studentModeBar.BackColor = Color.White;
        UiTheme.ApplyRoundCorners(_studentModeBar, 13);

        _btnStudentByNo.Text = "Öğrenci No ile Giriş";
        _btnStudentByNo.SetBounds(4, 4, 170, 30);
        _btnStudentByNo.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        _btnStudentByNo.Cursor = Cursors.Hand;
        UiTheme.ApplyRoundCorners(_btnStudentByNo, 10);
        _btnStudentByNo.Click += (_, _) =>
        {
            _studentLoginWithNumber = true;
            ApplyRoleTheme();
        };

        _btnStudentByMail.Text = "E-posta ile Giriş";
        _btnStudentByMail.SetBounds(176, 4, 170, 30);
        _btnStudentByMail.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        _btnStudentByMail.Cursor = Cursors.Hand;
        UiTheme.ApplyRoundCorners(_btnStudentByMail, 10);
        _btnStudentByMail.Click += (_, _) =>
        {
            _studentLoginWithNumber = false;
            ApplyRoleTheme();
        };
        _studentModeBar.Controls.AddRange(new Control[] { _btnStudentByNo, _btnStudentByMail });

        _lblIdentifier.Location = new Point(22, 96);
        _lblIdentifier.AutoSizeMode = LabelAutoSizeMode.Horizontal;
        _lblIdentifier.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        _txtIdentifier.SetBounds(20, 118, 350, 34);
        UiTheme.ApplyRoundCorners(_txtIdentifier, 11);

        var lblPass = new LabelControl
        {
            Text = "Parola",
            Location = new Point(22, 162),
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        lblPass.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblPass.Appearance.ForeColor = UiTheme.TextMain;

        _txtPassword.SetBounds(20, 184, 350, 34);
        _txtPassword.Properties.UseSystemPasswordChar = true;
        UiTheme.ApplyRoundCorners(_txtPassword, 11);

        _btnLogin.Text = "Giriş Yap";
        _btnLogin.SetBounds(20, 238, 350, 46);
        _btnLogin.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        _btnLogin.Appearance.ForeColor = Color.White;
        _btnLogin.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        _btnLogin.Cursor = Cursors.Hand;
        UiTheme.ApplyRoundCorners(_btnLogin, 15);
        _btnLogin.Click += (_, _) => DoLogin();

        _formCard.Controls.AddRange(new Control[]
        {
            _lblRoleHint, _studentModeBar, _lblIdentifier, _txtIdentifier, lblPass, _txtPassword, _btnLogin
        });

        // 3. Alt Kısım: Hızlı Deneme Hesabı Doldurma Butonu
        _btnFillDemo.SetBounds(26, 482, 390, 44);
        _btnFillDemo.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        _btnFillDemo.Appearance.BackColor = Color.FromArgb(241, 242, 250);
        _btnFillDemo.Appearance.ForeColor = UiTheme.NavyDark;
        _btnFillDemo.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _btnFillDemo.Cursor = Cursors.Hand;
        UiTheme.ApplyRoundCorners(_btnFillDemo, 14);
        _btnFillDemo.Click += (_, _) => FillDemoCredentials();

        _cardRoot.Controls.AddRange(new Control[]
        {
            lblBrand, lblSub, _roleBar, _formCard, _btnFillDemo
        });

        _cardRoot.Controls.Add(new PictureBox
        {
            Image = Branding.CreateLogo(44),
            SizeMode = PictureBoxSizeMode.Zoom,
            Bounds = new Rectangle(28, 18, 44, 44),
            BackColor = Color.White
        });
        Controls.Add(_cardRoot);
        AcceptButton = _btnLogin;

        ApplyRoleTheme();
    }

    private void SetupRoleTab(SimpleButton btn, string text, int x, UserRole role)
    {
        btn.Text = text;
        btn.SetBounds(x, 4, 126, 40);
        btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        btn.Cursor = Cursors.Hand;
        UiTheme.ApplyRoundCorners(btn, 13);
        btn.Click += (_, _) =>
        {
            _selectedRole = role;
            _txtIdentifier.Text = string.Empty;
            _txtPassword.Text = string.Empty;
            ApplyRoleTheme();
        };
    }

    private void ApplyRoleTheme()
    {
        // Seçili role göre uyumlu, göz yormayan ana ve yumuşak arka plan renkleri
        Color accent;
        Color softCardBg;
        Color inputBorder;

        if (_selectedRole == UserRole.Coach)
        {
            accent = Color.FromArgb(99, 115, 215);         // Koç: Net Mavi
            softCardBg = Color.FromArgb(236, 240, 252);   // Yumuşak Buz Mavisi zemin
            inputBorder = Color.FromArgb(170, 190, 240);
            _lblRoleHint.Text = "🧭 Koç Giriş Paneli";
        }
        else if (_selectedRole == UserRole.Admin)
        {
            accent = Color.FromArgb(48, 56, 90);          // Yönetici: Koyu Arduvaz Lacivert
            softCardBg = Color.FromArgb(233, 238, 246);   // Yumuşak Arduvaz zemin
            inputBorder = Color.FromArgb(148, 163, 184);
            _lblRoleHint.Text = "🛡️ Yönetici Giriş Paneli";
        }
        else
        {
            accent = Color.FromArgb(210, 100, 70);         // Öğrenci: Sıcak Turuncu
            softCardBg = Color.FromArgb(253, 240, 234);   // Yumuşak Şeftali/Krem zemin
            inputBorder = Color.FromArgb(246, 200, 160);
            _lblRoleHint.Text = "🎓 Öğrenci Giriş Paneli";
        }

        StyleTab(_btnRoleStudent, _selectedRole == UserRole.Student, accent);
        StyleTab(_btnRoleCoach, _selectedRole == UserRole.Coach, accent);
        StyleTab(_btnRoleAdmin, _selectedRole == UserRole.Admin, accent);

        _formCard.BackColor = softCardBg;
        _lblRoleHint.Appearance.ForeColor = accent;
        _lblIdentifier.Appearance.ForeColor = UiTheme.TextMain;
        _btnLogin.Appearance.BackColor = accent;

        UiTheme.StyleInput(_txtIdentifier, inputBorder, Color.White);
        UiTheme.StyleInput(_txtPassword, inputBorder, Color.White);

        // Öğrenciye özel 2 giriş modu düzeni
        bool isStudent = _selectedRole == UserRole.Student;
        _studentModeBar.Visible = isStudent;

        if (isStudent)
        {
            StyleSubMode(_btnStudentByNo, _studentLoginWithNumber, accent);
            StyleSubMode(_btnStudentByMail, !_studentLoginWithNumber, accent);

            _lblIdentifier.Location = new Point(22, 96);
            _txtIdentifier.Location = new Point(20, 118);
            _lblIdentifier.Text = _studentLoginWithNumber ? "Öğrenci Numarası" : "Öğrenci E-posta Adresi";
            _txtIdentifier.Properties.NullValuePrompt = _studentLoginWithNumber
                ? "Örn: 20260001"
                : "Örn: ogrenci@ogrenci.local";
            _btnFillDemo.Text = _studentLoginWithNumber
                ? "⚡ Demo Öğrenci Bilgilerini Doldur (Öğrenci No)"
                : "⚡ Demo Öğrenci Bilgilerini Doldur (E-posta)";
        }
        else
        {
            _lblIdentifier.Location = new Point(22, 62);
            _txtIdentifier.Location = new Point(20, 84);
            _lblIdentifier.Text = _selectedRole == UserRole.Coach ? "Koç E-posta Adresi" : "Yönetici E-posta Adresi";
            _txtIdentifier.Properties.NullValuePrompt = _selectedRole == UserRole.Coach
                ? "Örn: koc@ogrenci.local"
                : "Örn: admin@ogrenci.local";
            _btnFillDemo.Text = _selectedRole == UserRole.Coach
                ? "⚡ Demo Koç Hesabını Doldur"
                : "⚡ Demo Yönetici Hesabını Doldur";
        }
    }

    private static void StyleTab(SimpleButton btn, bool active, Color activeColor)
    {
        if (active)
        {
            btn.Appearance.BackColor = activeColor;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        }
        else
        {
            btn.Appearance.BackColor = Color.FromArgb(241, 242, 250);
            btn.Appearance.ForeColor = UiTheme.TextMuted;
            btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        }
    }

    private static void StyleSubMode(SimpleButton btn, bool active, Color accent)
    {
        if (active)
        {
            btn.Appearance.BackColor = accent;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        }
        else
        {
            btn.Appearance.BackColor = Color.White;
            btn.Appearance.ForeColor = UiTheme.TextMuted;
            btn.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        }
    }

    private void FillDemoCredentials()
    {
        var account = DemoData.Accounts.First(a => a.Role == _selectedRole);
        if (_selectedRole == UserRole.Student && _studentLoginWithNumber && !string.IsNullOrEmpty(DemoData.StudentNumber))
            _txtIdentifier.Text = DemoData.StudentNumber;
        else
            _txtIdentifier.Text = account.Email;

        _txtPassword.Text = account.Password;
    }

    private void DoLogin()
    {
        var result = _auth.Login(_txtIdentifier.Text, _txtPassword.Text, _selectedRole);
        if (!result.Success || result.Session is null)
        {
            XtraMessageBox.Show(result.Message, "Giriş Başarısız",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Session = result.Session;
        DialogResult = DialogResult.OK;
        Close();
    }
}

