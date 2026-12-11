using DevExpress.XtraEditors;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmChangePassword : XtraForm
{
    private readonly IAuthService _auth;
    private readonly UserSession _session;
    private readonly TextEdit _txtCurrent = new();
    private readonly TextEdit _txtNew = new();
    private readonly TextEdit _txtRepeat = new();

    public FrmChangePassword(IAuthService auth, UserSession session)
    {
        _auth = auth;
        _session = session;

        Text = "Parola Değiştir";
        ClientSize = new Size(340, 310);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var lblCurrent = new LabelControl { Text = "Mevcut parola", Location = new Point(20, 15) };
        _txtCurrent.SetBounds(20, 36, 300, 24);
        _txtCurrent.Properties.UseSystemPasswordChar = true;

        var lblNew = new LabelControl { Text = "Yeni parola (en az 8 karakter, harf ve rakam)", Location = new Point(20, 75) };
        _txtNew.SetBounds(20, 96, 300, 24);
        _txtNew.Properties.UseSystemPasswordChar = true;

        var lblRepeat = new LabelControl { Text = "Yeni parola (tekrar)", Location = new Point(20, 135) };
        _txtRepeat.SetBounds(20, 156, 300, 24);
        _txtRepeat.Properties.UseSystemPasswordChar = true;

        var btnSave = new SimpleButton { Text = "Değiştir" };
        btnSave.SetBounds(20, 215, 145, 38);
        btnSave.Click += OnSaveClick;

        var btnCancel = new SimpleButton { Text = "Vazgeç" };
        btnCancel.SetBounds(175, 215, 145, 38);
        btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.AddRange(new Control[]
        {
            lblCurrent, _txtCurrent, lblNew, _txtNew, lblRepeat, _txtRepeat, btnSave, btnCancel
        });
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        if (_txtNew.Text != _txtRepeat.Text)
        {
            XtraMessageBox.Show("Yeni parolalar aynı değil.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = _auth.ChangePassword(_session.Id, _txtCurrent.Text, _txtNew.Text);
        if (!result.Success)
        {
            XtraMessageBox.Show(result.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        XtraMessageBox.Show(result.Message, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }
}
