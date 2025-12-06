using subma.Domain.Models;

namespace subma.Data.Repositories;

public interface IInvoiceItemRepository : IRepository<InvoiceItem>
{
    Task<IEnumerable<InvoiceItem>> GetByInvoiceIdAsync(Guid invoiceId);
}

