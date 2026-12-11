using OgrenciTakip.Data.Entities;

namespace OgrenciTakip.Business.Services;

public interface IAuthService
{
    UserSession? Login(string email, string password);
    OperationResult Register(string fullName, string email, string password, UserRole role, string? studentNumber = null);
}
