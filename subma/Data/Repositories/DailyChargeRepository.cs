using Microsoft.EntityFrameworkCore;
using subma.Data;
using subma.Domain.Models;

namespace subma.Data.Repositories;

public class DailyChargeRepository : Repository<DailyCharge>, IDailyChargeRepository
{
    public DailyChargeRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<DailyCharge>> GetUninvoicedChargesByUserAsync(Guid userId, int year, int month)
    {
        return await _dbSet
            .Where(dc => dc.Subscription.UserId == userId 
                && dc.ChargeDate.Year == year 
                && dc.ChargeDate.Month == month
                && dc.InvoiceId == null)
            .Include(dc => dc.Subscription)
                .ThenInclude(s => s.SubscriptionItems)
            .Include(dc => dc.Application)
            .ToListAsync();
    }

    public async Task<bool> ExistsForDateAsync(Guid subscriptionId, DateOnly date)
    {
        return await _dbSet
            .AnyAsync(dc => dc.SubscriptionId == subscriptionId && dc.ChargeDate == date);
    }

    public async Task<IEnumerable<DailyCharge>> GetBySubscriptionIdAsync(Guid subscriptionId)
    {
        return await _dbSet
            .Where(dc => dc.SubscriptionId == subscriptionId)
            .Include(dc => dc.Application)
            .OrderBy(dc => dc.ChargeDate)
            .ToListAsync();
    }
}

