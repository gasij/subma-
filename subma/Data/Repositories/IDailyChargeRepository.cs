using subma.Domain.Models;

namespace subma.Data.Repositories;

public interface IDailyChargeRepository : IRepository<DailyCharge>
{
    Task<IEnumerable<DailyCharge>> GetUninvoicedChargesByUserAsync(Guid userId, int year, int month);
    Task<bool> ExistsForDateAsync(Guid subscriptionId, DateOnly date);
    Task<IEnumerable<DailyCharge>> GetBySubscriptionIdAsync(Guid subscriptionId);
}

