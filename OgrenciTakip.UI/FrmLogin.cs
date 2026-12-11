using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OgrenciTakip.Business;
using OgrenciTakip.Business.Services;
using OgrenciTakip.Data.Entities;

namespace OgrenciTakip.UI;

public class FrmLogin : XtraForm
{
    // Deneme hesapları panelini göstermek/gizlemek için. Teslimden önce istersen false yap.
    private static readonly bool ShowDemoAccounts = true;
    private static readonly UserRole[] Roles = { UserRole.Student, UserRole.Coach, UserRole.Admin };

    private readonly IAuthService _auth;
    private readonly RadioGroup _rgRole = new();
    private readonly LabelControl _lblIdentifier = new();
    private readonly TextEdit _txtIdentifier = new();
    private readonly TextEdit _txtPassword = new();
    private readonly SimpleButton _btnLogin = new();
    private readonly LabelControl _lblError = new();

    public UserSession? Session { get; private set; }

    public FrmLogin(IAuthService auth)
    {
        _auth = auth;

        Text = "Öğrenci Takip - Giriş";
        ClientSize = new Size(460, ShowDemoAccounts ? 500 : 330);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblTitle = new LabelControl { Text = "Öğrenci Takip Sistemi", Location = new Point(20, 15) };
        lblTitle.Appearance.Font = new Font("Segoe UI", 14, FontStyle.Bold);

        var lblType = new LabelControl { Text = "Giriş türü", Location = new Point(20, 55) };
        _rgRole.SetBounds(20, 75, 420, 30);
        _rgRole.Properties.Columns = 3;
        _rgRole.Properties.BorderStyle = BorderStyles.NoBorder;
        _rgRole.Properties.Items.AddRange(new RadioGroupItem[]
        {
            new RadioGroupItem(UserRole.Student, "Öğrenci"),
            new RadioGroupItem(UserRole.Coach, "Koç"),
            new RadioGroupItem(UserRole.Admin, "Yönetici")
        });
        _rgRole.SelectedIndex = 0;

        _lblIdentifier.Location = new Point(20, 120);
        _txtIdentifier.SetBounds(20, 142, 420, 24);

        var lblPassword = new LabelControl { Text = "Parola", Location = new Point(20, 180) };
        _txtPassword.SetBounds(20, 202, 420, 24);
        _txtPassword.Properties.UseSystemPasswordChar = true;

        _lblError.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _lblError.Location = new Point(20, 235);
        _lblError.Width = 420;
        _lblError.Appearance.ForeColor = Color.Firebrick;

        _btnLogin.Text = "Giriş Yap";
        _btnLogin.SetBounds(20, 275, 420, 40);
        _btnLogin.Click += OnLoginClick;
        AcceptButton = _btnLogin;

        Controls.AddRange(new Control[]
        {
            lblTitle, lblType, _rgRole, _lblIdentifier, _txtIdentifier,
            lblPassword, _txtPassword, _lblError, _btnLogin
        });

        if (ShowDemoAccounts)
        {
            var lblDemo = new LabelControl
            {
                Text = "Deneme hesapları (butona tıklayınca alanlar dolar):",
                Location = new Point(20, 335)
            };
            Controls.Add(lblDemo);

            int y = 362;
            foreach (var account in DemoData.Accounts)
            {
                var acc = account;

                var btn = new SimpleButton { Text = acc.Label };
                btn.SetBounds(20, y, 90, 28);
                btn.Click += (s, e) => FillDemo(acc.Role, acc.Email, acc.Password);

                string extra = acc.Role == UserRole.Student && DemoData.StudentNumber.Length > 0
                    ? $"   (öğrenci no: {DemoData.StudentNumber})"
                    : string.Empty;
                var lbl = new LabelControl
                {
                    Text = $"{acc.Email} / {acc.Password}{extra}",
                    Location = new Point(120, y + 6)
                };

                Controls.AddRange(new Control[] { btn, lbl });
                y += 38;
            }
        }

        _rgRole.SelectedIndexChanged += (s, e) => OnRoleChanged();
        OnRoleChanged();
    }

    private void OnRoleChanged()
    {
        bool isStudent = Roles[_rgRole.SelectedIndex] == UserRole.Student;
        _lblIdentifier.Text = isStudent ? "E-posta veya öğrenci numarası" : "E-posta";
        _lblError.Text = string.Empty;
    }

    private void FillDemo(UserRole role, string email, string password)
    {
        _rgRole.SelectedIndex = Array.IndexOf(Roles, role);
        _txtIdentifier.Text = email;
        _txtPassword.Text = password;
        _lblError.Text = string.Empty;
        _btnLogin.Focus();
    }

    private void OnLoginClick(object? sender, EventArgs e)
    {
        var role = Roles[_rgRole.SelectedIndex];
        var result = _auth.Login(_txtIdentifier.Text, _txtPassword.Text, role);

        if (!result.Success)
        {
            _lblError.Text = result.Message;
            _txtPassword.Text = string.Empty;
            _txtPassword.Focus();
            return;
        }

        Session = result.Session;
        DialogResult = DialogResult.OK;
        Close();
    }
}
