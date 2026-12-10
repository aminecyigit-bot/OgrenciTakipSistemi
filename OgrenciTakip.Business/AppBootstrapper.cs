using Microsoft.EntityFrameworkCore;
using OgrenciTakip.Business.Services;
using OgrenciTakip.Data;
using OgrenciTakip.Data.Entities;

namespace OgrenciTakip.Business;

// Uygulama açılırken veritabanını hazırlar. UI, Data katmanını doğrudan bilmesin diye burada.
public static class AppBootstrapper
{
    public static IAuthService Initialize()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "OgrenciTakip");
        Directory.CreateDirectory(folder);
        string dbPath = Path.Combine(folder, "ogrencitakip.db");

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={dbPath}")
            .Options;

        var db = new AppDbContext(options);
        db.Database.Migrate();

        var auth = new AuthService(db);

        // İlk çalıştırmada giriş yapılabilsin diye örnek yönetici (sadece geliştirme/demo için).
        if (!db.Users.Any())
            auth.Register("Sistem Yöneticisi", "admin@ogrenci.local", "Admin123!", UserRole.Admin);

        return auth;
    }
}
