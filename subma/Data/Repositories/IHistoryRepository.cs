using subma.Domain.Models;

namespace subma.Data.Repositories;

public interface IHistoryRepository : IRepository<History>
{
    Task<IEnumerable<History>> GetByPlaceIdAsync(Guid placeId);
    Task<IEnumerable<History>> GetBySubscriptionIdAsync(Guid subscriptionId);
}

