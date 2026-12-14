using DevExpress.XtraEditors;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

// Videodaki "Ayarlar" Ekranı (Profil Bilgileri + Şifre Değiştir)
public class FrmSettings : XtraForm
{
    private readonly IPlannerService _planner;
    private readonly IAuthService _auth;
    private readonly UserSession _session;

    private readonly TextEdit _txtName = new();
    private readonly TextEdit _txtCurrent = new();
    private readonly TextEdit _txtNew = new();
    private readonly TextEdit _txtRepeat = new();

    public FrmSettings(IPlannerService planner, IAuthService auth, UserSession session)
    {
        _planner = planner;
        _auth = auth;
        _session = session;

        Text = "Ayarlar";
        BackColor = Color.FromArgb(238, 241, 255);

        // Kart 1: Profil Bilgileri
        var cardProfile = new PanelControl { Location = new Point(24, 20), Size = new Size(640, 175) };
        cardProfile.Appearance.BackColor = Color.White;
        cardProfile.Appearance.Options.UseBackColor = true;

        var lblPHead = new LabelControl { Text = "Profil Bilgileri", Location = new Point(20, 16) };
        lblPHead.Appearance.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
        lblPHead.Appearance.ForeColor = Color.FromArgb(62, 70, 160);

        var lblEmail = new LabelControl { Text = $"E-posta: {session.Email}   |   Rol: {session.RoleName}", Location = new Point(20, 48) };
        lblEmail.Appearance.ForeColor = Color.DimGray;

        var lblName = new LabelControl { Text = "Ad Soyad", Location = new Point(20, 82) };
        _txtName.SetBounds(20, 104, 380, 26);
        _txtName.Text = session.FullName;

        var btnSaveName = new SimpleButton { Text = "Adı Güncelle" };
        btnSaveName.SetBounds(415, 102, 160, 30);
        btnSaveName.Appearance.BackColor = Color.FromArgb(242, 105, 70);
        btnSaveName.Appearance.ForeColor = Color.White;
        btnSaveName.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnSaveName.Click += (s, e) =>
        {
            var res = _planner.UpdateFullName(_session.Id, _txtName.Text);
            XtraMessageBox.Show(res.Message, "Profil", MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        };

        cardProfile.Controls.AddRange(new Control[] { lblPHead, lblEmail, lblName, _txtName, btnSaveName });

        // Kart 2: Şifre Değiştir
        var cardPass = new PanelControl { Location = new Point(24, 212), Size = new Size(640, 255) };
        cardPass.Appearance.BackColor = Color.White;
        cardPass.Appearance.Options.UseBackColor = true;

        var lblSHead = new LabelControl { Text = "Şifre Değiştir", Location = new Point(20, 16) };
        lblSHead.Appearance.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
        lblSHead.Appearance.ForeColor = Color.FromArgb(62, 70, 160);

        var lblC = new LabelControl { Text = "Mevcut Parola", Location = new Point(20, 54) };
        _txtCurrent.SetBounds(20, 74, 380, 24);
        _txtCurrent.Properties.UseSystemPasswordChar = true;

        var lblN = new LabelControl { Text = "Yeni Parola (en az 8 karakter, harf ve rakam)", Location = new Point(20, 108) };
        _txtNew.SetBounds(20, 128, 380, 24);
        _txtNew.Properties.UseSystemPasswordChar = true;

        var lblR = new LabelControl { Text = "Yeni Parola (Tekrar)", Location = new Point(20, 162) };
        _txtRepeat.SetBounds(20, 182, 380, 24);
        _txtRepeat.Properties.UseSystemPasswordChar = true;

        var btnPass = new SimpleButton { Text = "Şifreyi Güncelle" };
        btnPass.SetBounds(415, 180, 160, 30);
        btnPass.Appearance.BackColor = Color.FromArgb(62, 70, 160);
        btnPass.Appearance.ForeColor = Color.White;
        btnPass.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnPass.Click += (s, e) =>
        {
            if (_txtNew.Text != _txtRepeat.Text)
            {
                XtraMessageBox.Show("Yeni parolalar aynı değil.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var res = _auth.ChangePassword(_session.Id, _txtCurrent.Text, _txtNew.Text);
            XtraMessageBox.Show(res.Message, "Güvenlik", MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success)
            {
                _txtCurrent.Text = string.Empty;
                _txtNew.Text = string.Empty;
                _txtRepeat.Text = string.Empty;
            }
        };

        cardPass.Controls.AddRange(new Control[] { lblSHead, lblC, _txtCurrent, lblN, _txtNew, lblR, _txtRepeat, btnPass });

        Controls.Add(cardProfile);
        Controls.Add(cardPass);
    }
}
