using subma.Data;
using subma.Domain.Models;

namespace subma.Data.Repositories;

/// <summary>
/// Реализация репозитория для пользователей
/// </summary>
public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }
}

