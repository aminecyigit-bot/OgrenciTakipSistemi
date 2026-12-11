using Microsoft.EntityFrameworkCore;
using OgrenciTakip.Business.Services;
using OgrenciTakip.Data;
using OgrenciTakip.Data.Entities;

namespace OgrenciTakip.Business;

// Uygulama açılırken veritabanını hazırlar.
public static class AppBootstrapper
{
    public static AppServices Initialize()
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

        if (!db.Users.Any())
            auth.Register("Sistem Yöneticisi", "admin@ogrenci.local", "Admin123!", UserRole.Admin);

        return new AppServices(auth, new UserService(db), new CatalogService(db), new StudyService(db));
    }
}
