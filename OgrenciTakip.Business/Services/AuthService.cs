using OgrenciTakip.Business.Security;
using OgrenciTakip.Data;
using OgrenciTakip.Data.Entities;

namespace OgrenciTakip.Business.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;

    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    public UserSession? Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            return null;

        var user = _db.Users.FirstOrDefault(u => u.Email == email.Trim());
        if (user is null || !user.IsActive)
            return null;

        if (!PasswordHasher.Verify(password, user.PasswordHash))
            return null;

        return new UserSession(user.Id, user.FullName, user.Email, user.Role);
    }

    public OperationResult Register(string fullName, string email, string password, UserRole role, string? studentNumber = null)
    {
        fullName = (fullName ?? string.Empty).Trim();
        email = (email ?? string.Empty).Trim();
        studentNumber = studentNumber?.Trim();

        if (fullName.Length == 0)
            return new OperationResult(false, "Ad soyad boş olamaz.");
        if (!EmailValidator.TryValidate(email, out string emailError))
            return new OperationResult(false, emailError);
        if (string.IsNullOrEmpty(password) || password.Length < 6)
            return new OperationResult(false, "Parola en az 6 karakter olmalı.");
        if (_db.Users.Any(u => u.Email == email))
            return new OperationResult(false, "Bu e-posta zaten kayıtlı.");

        if (role == UserRole.Student)
        {
            if (string.IsNullOrEmpty(studentNumber))
                return new OperationResult(false, "Öğrenci numarası boş olamaz.");
            if (_db.StudentProfiles.Any(s => s.StudentNumber == studentNumber))
                return new OperationResult(false, "Bu öğrenci numarası zaten kayıtlı.");
        }

        var user = new User
        {
            FullName = fullName,
            Email = email,
            PasswordHash = PasswordHasher.Hash(password),
            Role = role
        };

        if (role == UserRole.Student)
            user.StudentProfile = new StudentProfile { StudentNumber = studentNumber! };

        _db.Users.Add(user);
        _db.SaveChanges();
        return new OperationResult(true, "Kayıt oluşturuldu.");
    }
}
