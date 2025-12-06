using subma.Domain.Models;

namespace subma.Services;

/// <summary>
/// Сервис для работы с пользователями
/// Содержит бизнес-логику, связанную с пользователями
/// </summary>
public interface IUserService
{
    Task<User?> GetUserByIdAsync(Guid id);
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<User> CreateUserAsync(User user);
    Task UpdateUserAsync(User user);
    Task DeleteUserAsync(Guid id);
}

