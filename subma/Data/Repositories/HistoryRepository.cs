using Microsoft.EntityFrameworkCore;
using subma.Data;
using subma.Domain.Models;

namespace subma.Data.Repositories;

public class HistoryRepository : Repository<History>, IHistoryRepository
{
    public HistoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<History>> GetByPlaceIdAsync(Guid placeId)
    {
        return await _dbSet
            .Where(h => h.PlaceId == placeId)
            .Include(h => h.Application)
            .Include(h => h.Subscription)
            .ToListAsync();
    }

    public async Task<IEnumerable<History>> GetBySubscriptionIdAsync(Guid subscriptionId)
    {
        return await _dbSet
            .Where(h => h.SubscriptionId == subscriptionId)
            .Include(h => h.Place)
            .Include(h => h.Application)
            .ToListAsync();
    }
}

