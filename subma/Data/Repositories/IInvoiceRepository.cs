using subma.Domain.Models;

namespace subma.Data.Repositories;

public interface IInvoiceRepository : IRepository<Invoice>
{
    Task<IEnumerable<Invoice>> GetByUserIdAsync(Guid userId);
    Task<Invoice?> GetInvoiceWithItemsAsync(Guid id);
}

