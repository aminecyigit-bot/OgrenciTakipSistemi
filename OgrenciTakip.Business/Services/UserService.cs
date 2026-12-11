using Microsoft.EntityFrameworkCore;
using OgrenciTakip.Data;

namespace OgrenciTakip.Business.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<UserListItem> GetAll()
    {
        var users = _db.Users
            .Include(u => u.StudentProfile)
            .OrderBy(u => u.FullName)
            .ToList();

        return users
            .Select(u => new UserListItem
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Role = RoleText.Of(u.Role),
                StudentNumber = u.StudentProfile?.StudentNumber ?? string.Empty,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt.ToLocalTime()
            })
            .ToList();
    }

    public OperationResult SetActive(int userId, bool isActive, int actingUserId)
    {
        var user = _db.Users.Find(userId);
        if (user is null)
            return new OperationResult(false, "Kullanıcı bulunamadı.");

        if (userId == actingUserId && !isActive)
            return new OperationResult(false, "Kendi hesabınızı pasif yapamazsınız.");

        user.IsActive = isActive;
        _db.SaveChanges();
        return new OperationResult(true, "Kullanıcı güncellendi.");
    }
}
