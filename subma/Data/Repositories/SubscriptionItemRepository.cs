using Microsoft.EntityFrameworkCore;
using subma.Data;
using subma.Domain.Models;

namespace subma.Data.Repositories;

public class SubscriptionItemRepository : Repository<SubscriptionItem>, ISubscriptionItemRepository
{
    public SubscriptionItemRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<SubscriptionItem>> GetBySubscriptionIdAsync(Guid subscriptionId)
    {
        return await _dbSet
            .Where(si => si.SubscriptionId == subscriptionId)
            .Include(si => si.Place)
            .ToListAsync();
    }
}

