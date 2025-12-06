using Microsoft.EntityFrameworkCore;
using subma.Data;
using subma.Domain.Models;

namespace subma.Data.Repositories;

public class SubscriptionRepository : Repository<Subscription>, ISubscriptionRepository
{
    public SubscriptionRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Subscription>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Where(s => s.UserId == userId)
            .Include(s => s.Application)
            .Include(s => s.SubscriptionItems)
                .ThenInclude(si => si.Place)
            .ToListAsync();
    }

    public async Task<IEnumerable<Subscription>> GetActiveSubscriptionsAsync()
    {
        return await _dbSet
            .Where(s => s.Status == 0 && s.PausedAt == null)
            .Include(s => s.User)
            .Include(s => s.Application)
            .ToListAsync();
    }
}

