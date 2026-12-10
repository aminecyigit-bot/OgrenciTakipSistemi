using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmMain : Form
{
    public FrmMain(UserSession session)
    {
        Text = "Öğrenci Takip Sistemi";
        ClientSize = new Size(800, 500);
        StartPosition = FormStartPosition.CenterScreen;

        var menu = new MenuStrip();

        var mnuFile = new ToolStripMenuItem("Dosya");
        mnuFile.DropDownItems.Add(new ToolStripMenuItem("Çıkış", null, (s, e) => Close()));
        menu.Items.Add(mnuFile);

        // Menü role göre şekillenir.
        if (session.IsAdmin)
            menu.Items.Add(new ToolStripMenuItem("Kullanıcı Yönetimi"));
        if (session.IsAdmin || session.IsCoach)
            menu.Items.Add(new ToolStripMenuItem("Öğrenciler"));
        if (session.IsStudent)
            menu.Items.Add(new ToolStripMenuItem("Çalışmalarım"));

        var lblWelcome = new Label
        {
            Text = $"Hoş geldin, {session.FullName} ({session.RoleName})",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 16)
        };

        Controls.Add(lblWelcome);
        Controls.Add(menu);
        MainMenuStrip = menu;
    }
}
