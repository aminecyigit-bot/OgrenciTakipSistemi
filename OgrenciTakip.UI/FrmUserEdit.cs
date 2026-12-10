using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OgrenciTakip.Business.Services;
using OgrenciTakip.Data.Entities;

namespace OgrenciTakip.UI;

public class FrmUserEdit : XtraForm
{
    private readonly IAuthService _auth;
    private readonly TextEdit _txtName = new();
    private readonly TextEdit _txtEmail = new();
    private readonly TextEdit _txtPassword = new();
    private readonly ComboBoxEdit _cmbRole = new();

    public FrmUserEdit(IAuthService auth)
    {
        _auth = auth;

        Text = "Yeni Kullanıcı";
        ClientSize = new Size(340, 330);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var lblName = new LabelControl { Text = "Ad Soyad", Location = new Point(20, 15) };
        _txtName.SetBounds(20, 36, 300, 24);

        var lblEmail = new LabelControl { Text = "E-posta", Location = new Point(20, 75) };
        _txtEmail.SetBounds(20, 96, 300, 24);

        var lblPassword = new LabelControl { Text = "Parola (en az 6 karakter)", Location = new Point(20, 135) };
        _txtPassword.SetBounds(20, 156, 300, 24);
        _txtPassword.Properties.UseSystemPasswordChar = true;

        var lblRole = new LabelControl { Text = "Rol", Location = new Point(20, 195) };
        string[] roles = Enum.GetNames<UserRole>();
        _cmbRole.Properties.Items.AddRange(roles);
        _cmbRole.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbRole.SelectedIndex = Array.IndexOf(roles, nameof(UserRole.Student));
        _cmbRole.SetBounds(20, 216, 300, 24);

        var btnSave = new SimpleButton { Text = "Kaydet" };
        btnSave.SetBounds(20, 265, 145, 38);
        btnSave.Click += OnSaveClick;

        var btnCancel = new SimpleButton { Text = "Vazgeç" };
        btnCancel.SetBounds(175, 265, 145, 38);
        btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.AddRange(new Control[]
        {
            lblName, _txtName, lblEmail, _txtEmail, lblPassword, _txtPassword,
            lblRole, _cmbRole, btnSave, btnCancel
        });
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        var role = Enum.Parse<UserRole>(_cmbRole.Text);
        var result = _auth.Register(_txtName.Text, _txtEmail.Text, _txtPassword.Text, role);

        if (!result.Success)
        {
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
