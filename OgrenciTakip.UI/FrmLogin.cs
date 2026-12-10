using DevExpress.XtraEditors;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmLogin : XtraForm
{
    private readonly IAuthService _auth;
    private readonly TextEdit _txtEmail = new();
    private readonly TextEdit _txtPassword = new();
    private readonly SimpleButton _btnLogin = new();
    private readonly LabelControl _lblError = new();

    public UserSession? Session { get; private set; }

    public FrmLogin(IAuthService auth)
    {
        _auth = auth;

        Text = "Öğrenci Takip - Giriş";
        ClientSize = new Size(340, 230);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblEmail = new LabelControl { Text = "E-posta", Location = new Point(20, 20) };
        _txtEmail.SetBounds(20, 42, 300, 24);

        var lblPassword = new LabelControl { Text = "Parola", Location = new Point(20, 80) };
        _txtPassword.SetBounds(20, 102, 300, 24);
        _txtPassword.Properties.UseSystemPasswordChar = true;

        _lblError.Location = new Point(20, 138);
        _lblError.Appearance.ForeColor = Color.Firebrick;

        _btnLogin.Text = "Giriş Yap";
        _btnLogin.SetBounds(20, 170, 300, 38);
        _btnLogin.Click += OnLoginClick;
        AcceptButton = _btnLogin;

        Controls.AddRange(new Control[] { lblEmail, _txtEmail, lblPassword, _txtPassword, _lblError, _btnLogin });
    }

    private void OnLoginClick(object? sender, EventArgs e)
    {
        var session = _auth.Login(_txtEmail.Text, _txtPassword.Text);
        if (session is null)
        {
            _lblError.Text = "E-posta veya parola hatalı.";
            _txtPassword.Text = string.Empty;
            _txtPassword.Focus();
            return;
        }

        Session = session;
        DialogResult = DialogResult.OK;
        Close();
    }
}
