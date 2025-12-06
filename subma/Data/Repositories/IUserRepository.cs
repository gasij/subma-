using subma.Domain.Models;

namespace subma.Data.Repositories;

/// <summary>
/// Репозиторий для работы с пользователями
/// Может содержать специфичные методы для User, помимо базовых CRUD операций
/// </summary>
public interface IUserRepository : IRepository<User>
{
    // Здесь можно добавить специфичные методы для User, если потребуется
    // Например: Task<User?> GetUserWithSubscriptionsAsync(Guid id);
}

