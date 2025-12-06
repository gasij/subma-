using Microsoft.EntityFrameworkCore;
using subma.Data;
using subma.Domain.Models;

namespace subma.Data.Repositories;

public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
{
    public InvoiceRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Invoice>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Where(i => i.UserId == userId)
            .Include(i => i.InvoiceItems)
                .ThenInclude(ii => ii.Application)
            .Include(i => i.InvoiceItems)
                .ThenInclude(ii => ii.Place)
            .OrderByDescending(i => i.CreateAt)
            .ToListAsync();
    }

    public async Task<Invoice?> GetInvoiceWithItemsAsync(Guid id)
    {
        return await _dbSet
            .Include(i => i.User)
            .Include(i => i.InvoiceItems)
                .ThenInclude(ii => ii.Application)
            .Include(i => i.InvoiceItems)
                .ThenInclude(ii => ii.Place)
            .FirstOrDefaultAsync(i => i.Id == id);
    }
}

