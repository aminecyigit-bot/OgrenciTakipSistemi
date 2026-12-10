using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmLogin : Form
{
    private readonly IAuthService _auth;
    private readonly TextBox _txtEmail = new();
    private readonly TextBox _txtPassword = new();
    private readonly Button _btnLogin = new();
    private readonly Label _lblError = new();

    public UserSession? Session { get; private set; }

    public FrmLogin(IAuthService auth)
    {
        _auth = auth;

        Text = "Öğrenci Takip - Giriş";
        ClientSize = new Size(340, 220);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblEmail = new Label { Text = "E-posta", Left = 20, Top = 20, AutoSize = true };
        _txtEmail.SetBounds(20, 42, 300, 27);

        var lblPassword = new Label { Text = "Parola", Left = 20, Top = 80, AutoSize = true };
        _txtPassword.SetBounds(20, 102, 300, 27);
        _txtPassword.UseSystemPasswordChar = true;

        _lblError.SetBounds(20, 135, 300, 20);
        _lblError.ForeColor = Color.Firebrick;

        _btnLogin.Text = "Giriş Yap";
        _btnLogin.SetBounds(20, 165, 300, 35);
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
            _txtPassword.Clear();
            _txtPassword.Focus();
            return;
        }

        Session = session;
        DialogResult = DialogResult.OK;
        Close();
    }
}
