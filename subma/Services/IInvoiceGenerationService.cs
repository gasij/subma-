using subma.Domain.Models;

namespace subma.Services;

/// <summary>
/// Сервис для формирования счетов в конце месяца
/// </summary>
public interface IInvoiceGenerationService
{
    /// <summary>
    /// Сформировать счета для всех пользователей за указанный месяц
    /// </summary>
    Task<IEnumerable<Invoice>> GenerateInvoicesForMonthAsync(int year, int month);

    /// <summary>
    /// Сформировать счет для конкретного пользователя за указанный месяц
    /// </summary>
    Task<Invoice?> GenerateInvoiceForUserAsync(Guid userId, int year, int month);
}

