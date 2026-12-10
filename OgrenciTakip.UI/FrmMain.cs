using DevExpress.XtraEditors;
using OgrenciTakip.Business;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmMain : XtraForm
{
    public FrmMain(UserSession session, AppServices services)
    {
        Text = "Öğrenci Takip Sistemi";
        ClientSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;

        var menu = new MenuStrip();

        var mnuFile = new ToolStripMenuItem("Dosya");
        mnuFile.DropDownItems.Add(new ToolStripMenuItem("Çıkış", null, (s, e) => Close()));
        menu.Items.Add(mnuFile);

        // Menü role göre şekillenir.
        if (session.IsAdmin)
        {
            var mnuUsers = new ToolStripMenuItem("Kullanıcı Yönetimi");
            mnuUsers.Click += (s, e) =>
            {
                using var form = new FrmUsers(services.Users, services.Auth, session);
                form.ShowDialog(this);
            };
            menu.Items.Add(mnuUsers);
        }
        if (session.IsAdmin || session.IsCoach)
            menu.Items.Add(new ToolStripMenuItem("Öğrenciler"));
        if (session.IsStudent)
            menu.Items.Add(new ToolStripMenuItem("Çalışmalarım"));

        var lblWelcome = new LabelControl
        {
            Text = $"Hoş geldin, {session.FullName} ({session.RoleName})",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        lblWelcome.Appearance.Font = new Font("Segoe UI", 16);
        lblWelcome.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblWelcome.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

        Controls.Add(lblWelcome);
        Controls.Add(menu);
        MainMenuStrip = menu;
    }
}
