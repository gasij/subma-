using System.Linq.Expressions;

namespace subma.Data.Repositories;

/// <summary>
/// Базовый интерфейс репозитория с общими операциями CRUD
/// Использует Generic для работы с любой сущностью
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<bool> ExistsAsync(Guid id);
}

