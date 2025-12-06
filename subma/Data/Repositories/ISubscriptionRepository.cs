using subma.Domain.Models;

namespace subma.Data.Repositories;

public interface ISubscriptionRepository : IRepository<Subscription>
{
    Task<IEnumerable<Subscription>> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<Subscription>> GetActiveSubscriptionsAsync();
}

