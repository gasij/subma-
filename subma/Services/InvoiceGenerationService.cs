using subma.Data.Repositories;
using subma.Domain.Models;

namespace subma.Services;

public class InvoiceGenerationService : IInvoiceGenerationService
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IDailyChargeRepository _dailyChargeRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPlaceRepository _placeRepository;

    public InvoiceGenerationService(
        IInvoiceRepository invoiceRepository,
        IDailyChargeRepository dailyChargeRepository,
        IUserRepository userRepository,
        IPlaceRepository placeRepository)
    {
        _invoiceRepository = invoiceRepository;
        _dailyChargeRepository = dailyChargeRepository;
        _userRepository = userRepository;
        _placeRepository = placeRepository;
    }

    public async Task<IEnumerable<Invoice>> GenerateInvoicesForMonthAsync(int year, int month)
    {
        var users = await _userRepository.GetAllAsync();
        var invoices = new List<Invoice>();

        foreach (var user in users)
        {
            var invoice = await GenerateInvoiceForUserAsync(user.Id, year, month);
            if (invoice != null)
            {
                invoices.Add(invoice);
            }
        }

        return invoices;
    }

    public async Task<Invoice?> GenerateInvoiceForUserAsync(Guid userId, int year, int month)
    {
        // Проверяем, не создан ли уже счет за этот месяц
        var existingInvoices = await _invoiceRepository.GetByUserIdAsync(userId);
        var existingInvoice = existingInvoices.FirstOrDefault(i => i.Year == year && i.Month == month);
        if (existingInvoice != null)
        {
            throw new ArgumentException($"Счет за {year}-{month:D2} уже существует для пользователя {userId}");
        }

        // Получаем все неоплаченные начисления за месяц
        var charges = await _dailyChargeRepository.GetUninvoicedChargesByUserAsync(userId, year, month);
        
        if (!charges.Any())
        {
            return null; // Нет начислений для этого пользователя за этот месяц
        }

        // Группируем начисления по приложению
        var groupedCharges = charges
            .GroupBy(c => c.ApplicationId)
            .ToList();

        // Создаем счет
        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Year = year,
            Month = month,
            CreateAt = DateTime.UtcNow,
            InvoiceItems = new List<InvoiceItem>()
        };

        // Для каждого приложения создаем InvoiceItem
        foreach (var group in groupedCharges)
        {
            var applicationCharges = group.ToList();
            var daysCount = applicationCharges.Count;
            var pricePerDay = applicationCharges.First().Price;
            var totalPrice = daysCount * pricePerDay;

            // Получаем первое место из подписки (если есть SubscriptionItems)
            var firstCharge = applicationCharges.First();
            var subscription = firstCharge.Subscription;
            var placeId = subscription.SubscriptionItems?.FirstOrDefault()?.PlaceId ?? Guid.Empty;

            var invoiceItem = new InvoiceItem
            {
                Id = Guid.NewGuid(),
                InvoiceId = invoice.Id,
                ApplicationId = firstCharge.ApplicationId,
                PlaceId = placeId,
                DaysCount = daysCount,
                PricePerDay = pricePerDay,
                Price = totalPrice
            };

            invoice.InvoiceItems.Add(invoiceItem);

            // Обновляем DailyCharge, чтобы связать их со счетом
            foreach (var charge in applicationCharges)
            {
                charge.InvoiceId = invoice.Id;
                await _dailyChargeRepository.UpdateAsync(charge);
            }
        }

        // Сохраняем счет
        await _invoiceRepository.AddAsync(invoice);

        return invoice;
    }
}

