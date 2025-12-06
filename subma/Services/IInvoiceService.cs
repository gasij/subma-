using subma.Domain.Models;

namespace subma.Services;

public interface IInvoiceService
{
    Task<Invoice?> GetInvoiceByIdAsync(Guid id);
    Task<Invoice?> GetInvoiceWithItemsAsync(Guid id);
    Task<IEnumerable<Invoice>> GetAllInvoicesAsync();
    Task<IEnumerable<Invoice>> GetInvoicesByUserIdAsync(Guid userId);
    Task<Invoice> CreateInvoiceAsync(Invoice invoice);
    Task UpdateInvoiceAsync(Invoice invoice);
    Task DeleteInvoiceAsync(Guid id);
}

