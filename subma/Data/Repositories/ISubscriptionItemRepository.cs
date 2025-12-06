using subma.Domain.Models;

namespace subma.Data.Repositories;

public interface ISubscriptionItemRepository : IRepository<SubscriptionItem>
{
    Task<IEnumerable<SubscriptionItem>> GetBySubscriptionIdAsync(Guid subscriptionId);
}

