namespace OgrenciTakip.Business.Services;

public sealed record UserListItem(int Id, string FullName, string Email, string Role, bool IsActive, DateTime CreatedAt);

public interface IUserService
{
    IReadOnlyList<UserListItem> GetAll();
    OperationResult SetActive(int userId, bool isActive, int actingUserId);
}
