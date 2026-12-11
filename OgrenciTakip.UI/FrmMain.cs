using DevExpress.XtraEditors;
using OgrenciTakip.Business;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

public class FrmMain : XtraForm
{
    // True ise Program, giriş ekranını yeniden gösterir.
    public bool LoggedOut { get; private set; }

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
        mnuFile.DropDownItems.Add(new ToolStripSeparator());
        mnuFile.DropDownItems.Add(new ToolStripMenuItem("Çıkış Yap (Giriş Ekranına Dön)", null, (s, e) =>
        {
            LoggedOut = true;
            Close();
        }));
        mnuFile.DropDownItems.Add(new ToolStripMenuItem("Uygulamadan Çık", null, (s, e) => Close()));
        menu.Items.Add(mnuFile);

        // Menü role göre şekillenir. (Asıl yetki kontrolü servis katmanında da yapılır.)
        if (session.IsAdmin)
        {
            AddMenu(menu, "Kullanıcı Yönetimi", () => new FrmUsers(services.Users, services.Auth, session));
            AddMenu(menu, "Öğrenciler", () => new FrmStudents(services.Students, session));
            AddMenu(menu, "Koçlar", () => new FrmCoaches(services.Students, session));
        }
        if (session.IsCoach)
            AddMenu(menu, "Öğrencilerim", () => new FrmStudents(services.Students, session));
        if (session.IsAdmin || session.IsCoach)
            AddMenu(menu, "Dersler ve Konular", () => new FrmCourses(services.Catalog));
        if (session.IsStudent)
        {
            AddMenu(menu, "Çalışmalarım", () => new FrmStudy(services.Catalog, services.Study, session));
            menu.Items.Add(new ToolStripMenuItem("Soru Üret (yakında)") { Enabled = false });
        }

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
            try
            {
                using var form = createForm();
                form.ShowDialog(this);
            }
            catch (UnauthorizedAccessException ex)
            {
                XtraMessageBox.Show(ex.Message, "Yetki", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Ekran açılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };
        menu.Items.Add(item);
    }
}
