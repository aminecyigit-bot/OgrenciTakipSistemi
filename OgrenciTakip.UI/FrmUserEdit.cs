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
    private readonly TextEdit _txtStudentNo = new();

    public FrmUserEdit(IAuthService auth)
    {
        _auth = auth;

        Text = "Yeni Kullanıcı";
        ClientSize = new Size(340, 400);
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

        var lblStudentNo = new LabelControl { Text = "Öğrenci No (sadece öğrenci için)", Location = new Point(20, 255) };
        _txtStudentNo.SetBounds(20, 276, 300, 24);
        _cmbRole.SelectedIndexChanged += (s, e) =>
            _txtStudentNo.Enabled = _cmbRole.Text == nameof(UserRole.Student);

        var btnSave = new SimpleButton { Text = "Kaydet" };
        btnSave.SetBounds(20, 330, 145, 38);
        btnSave.Click += OnSaveClick;

        var btnCancel = new SimpleButton { Text = "Vazgeç" };
        btnCancel.SetBounds(175, 330, 145, 38);
        btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.AddRange(new Control[]
        {
            lblName, _txtName, lblEmail, _txtEmail, lblPassword, _txtPassword,
            lblRole, _cmbRole, lblStudentNo, _txtStudentNo, btnSave, btnCancel
        });
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        var role = Enum.Parse<UserRole>(_cmbRole.Text);
        string? studentNo = role == UserRole.Student ? _txtStudentNo.Text : null;
        var result = _auth.Register(_txtName.Text, _txtEmail.Text, _txtPassword.Text, role, studentNo);

        if (!result.Success)
        {
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
