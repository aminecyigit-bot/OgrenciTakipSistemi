using OgrenciTakip.Business;
using OgrenciTakip.Business.Services;

namespace OgrenciTakip.UI;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        IAuthService auth;
        try
        {
            auth = AppBootstrapper.Initialize();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veritabanı başlatılamadı:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        using var login = new FrmLogin(auth);
        if (login.ShowDialog() != DialogResult.OK || login.Session is null)
            return;

        Application.Run(new FrmMain(login.Session));
    }
}
