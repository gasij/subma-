using Microsoft.EntityFrameworkCore;
using subma.Data;
using subma.Domain.Models;

namespace subma.Data.Repositories;

public class InvoiceItemRepository : Repository<InvoiceItem>, IInvoiceItemRepository
{
    public InvoiceItemRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<InvoiceItem>> GetByInvoiceIdAsync(Guid invoiceId)
    {
        return await _dbSet
            .Where(ii => ii.InvoiceId == invoiceId)
            .Include(ii => ii.Application)
            .Include(ii => ii.Place)
            .ToListAsync();
    }
}

