using subma.Data.Repositories;
using subma.Domain.Models;

namespace subma.Services;

public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IUserRepository _userRepository;

    public InvoiceService(
        IInvoiceRepository invoiceRepository,
        IUserRepository userRepository)
    {
        _invoiceRepository = invoiceRepository;
        _userRepository = userRepository;
    }

    public async Task<Invoice?> GetInvoiceByIdAsync(Guid id)
    {
        return await _invoiceRepository.GetByIdAsync(id);
    }

    public async Task<Invoice?> GetInvoiceWithItemsAsync(Guid id)
    {
        return await _invoiceRepository.GetInvoiceWithItemsAsync(id);
    }

    public async Task<IEnumerable<Invoice>> GetAllInvoicesAsync()
    {
        return await _invoiceRepository.GetAllAsync();
    }

    public async Task<IEnumerable<Invoice>> GetInvoicesByUserIdAsync(Guid userId)
    {
        return await _invoiceRepository.GetByUserIdAsync(userId);
    }

    public async Task<Invoice> CreateInvoiceAsync(Invoice invoice)
    {
        // Валидация бизнес-правил
        if (invoice.Month < 1 || invoice.Month > 12)
        {
            throw new ArgumentException("Месяц должен быть в диапазоне от 1 до 12");
        }

        if (invoice.Year < 2000 || invoice.Year > 2100)
        {
            throw new ArgumentException("Год должен быть в разумном диапазоне");
        }

        // Проверка существования пользователя
        var user = await _userRepository.GetByIdAsync(invoice.UserId);
        if (user == null)
        {
            throw new ArgumentException($"Пользователь с ID {invoice.UserId} не найден");
        }

        if (invoice.Id == Guid.Empty)
        {
            invoice.Id = Guid.NewGuid();
        }

        if (invoice.CreateAt == default)
        {
            invoice.CreateAt = DateTime.UtcNow;
        }

        return await _invoiceRepository.AddAsync(invoice);
    }

    public async Task UpdateInvoiceAsync(Invoice invoice)
    {
        if (invoice.Month < 1 || invoice.Month > 12)
        {
            throw new ArgumentException("Месяц должен быть в диапазоне от 1 до 12");
        }

        if (invoice.Year < 2000 || invoice.Year > 2100)
        {
            throw new ArgumentException("Год должен быть в разумном диапазоне");
        }

        var existingInvoice = await _invoiceRepository.GetByIdAsync(invoice.Id);
        if (existingInvoice == null)
        {
            throw new ArgumentException($"Счет с ID {invoice.Id} не найден");
        }

        await _invoiceRepository.UpdateAsync(invoice);
    }

    public async Task DeleteInvoiceAsync(Guid id)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(id);
        if (invoice == null)
        {
            throw new ArgumentException($"Счет с ID {id} не найден");
        }

        await _invoiceRepository.DeleteAsync(invoice);
    }
}

