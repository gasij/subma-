using subma.Data.Repositories;
using subma.Domain.Models;

namespace subma.Services;

/// <summary>
/// Реализация сервиса для пользователей
/// Инкапсулирует бизнес-логику работы с пользователями
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User?> GetUserByIdAsync(Guid id)
    {
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _userRepository.GetAllAsync();
    }

    public async Task<User> CreateUserAsync(User user)
    {
        // Генерируем новый ID, если не указан
        if (user.Id == Guid.Empty)
        {
            user.Id = Guid.NewGuid();
        }

        return await _userRepository.AddAsync(user);
    }

    public async Task UpdateUserAsync(User user)
    {
        var existingUser = await _userRepository.GetByIdAsync(user.Id);
        if (existingUser == null)
        {
            throw new ArgumentException($"Пользователь с ID {user.Id} не найден");
        }

        await _userRepository.UpdateAsync(user);
    }

    public async Task DeleteUserAsync(Guid id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
        {
            throw new ArgumentException($"Пользователь с ID {id} не найден");
        }

        await _userRepository.DeleteAsync(user);
    }
}

