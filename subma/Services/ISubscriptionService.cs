using subma.Domain.Models;

namespace subma.Services;

public interface ISubscriptionService
{
    Task<Subscription?> GetSubscriptionByIdAsync(Guid id);
    Task<IEnumerable<Subscription>> GetAllSubscriptionsAsync();
    Task<IEnumerable<Subscription>> GetSubscriptionsByUserIdAsync(Guid userId);
    Task<IEnumerable<Subscription>> GetActiveSubscriptionsAsync();
    Task<Subscription> CreateSubscriptionAsync(Subscription subscription);
    Task UpdateSubscriptionAsync(Subscription subscription);
    Task DeleteSubscriptionAsync(Guid id);
    
    /// <summary>
    /// Приостановить подписку
    /// </summary>
    Task<Subscription> PauseSubscriptionAsync(Guid id);
    
    /// <summary>
    /// Возобновить подписку
    /// </summary>
    Task<Subscription> ResumeSubscriptionAsync(Guid id);
}

