using DevExpress.XtraEditors;
using OgrenciTakip.Business;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmMain : XtraForm
{
    public FrmMain(UserSession session, AppServices services)
    {
        Text = $"Öğrenci Takip Sistemi - {session.RoleName}";
        ClientSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;

        var menu = new MenuStrip();

        var mnuFile = new ToolStripMenuItem("Dosya");
        mnuFile.DropDownItems.Add(new ToolStripMenuItem("Parola Değiştir", null, (s, e) =>
        {
            using var form = new FrmChangePassword(services.Auth, session);
            form.ShowDialog(this);
        }));
        mnuFile.DropDownItems.Add(new ToolStripMenuItem("Çıkış", null, (s, e) => Close()));
        menu.Items.Add(mnuFile);

        // Menü role göre şekillenir.
        if (session.IsAdmin)
            AddMenu(menu, "Kullanıcı Yönetimi", () => new FrmUsers(services.Users, services.Auth, session));
        if (session.IsAdmin || session.IsCoach)
            AddMenu(menu, "Dersler ve Konular", () => new FrmCourses(services.Catalog));
        if (session.IsAdmin || session.IsCoach)
            menu.Items.Add(new ToolStripMenuItem("Öğrenciler"));
        if (session.IsStudent)
            AddMenu(menu, "Çalışmalarım", () => new FrmStudy(services.Catalog, services.Study, session));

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

    private void AddMenu(MenuStrip menu, string text, Func<Form> createForm)
    {
        var item = new ToolStripMenuItem(text);
        item.Click += (s, e) =>
        {
            using var form = createForm();
            form.ShowDialog(this);
        };
        menu.Items.Add(item);
    }
}
