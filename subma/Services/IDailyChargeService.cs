using subma.Domain.Models;

namespace subma.Services;

/// <summary>
/// Сервис для ежедневного начисления за подписки
/// </summary>
public interface IDailyChargeService
{
    /// <summary>
    /// Создать начисление за сегодня для всех активных подписок
    /// Вызывается ежедневно (например, через cron job или scheduled task)
    /// </summary>
    Task ProcessDailyChargesAsync();

    /// <summary>
    /// Создать начисление за конкретную дату для подписки
    /// </summary>
    Task<DailyCharge> CreateChargeForSubscriptionAsync(Guid subscriptionId, DateOnly date);
}

