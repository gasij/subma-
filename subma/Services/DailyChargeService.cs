using subma.Data.Repositories;
using subma.Domain.Models;

namespace subma.Services;

public class DailyChargeService : IDailyChargeService
{
    private readonly IDailyChargeRepository _dailyChargeRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IApplicationRepository _applicationRepository;

    public DailyChargeService(
        IDailyChargeRepository dailyChargeRepository,
        ISubscriptionRepository subscriptionRepository,
        IApplicationRepository applicationRepository)
    {
        _dailyChargeRepository = dailyChargeRepository;
        _subscriptionRepository = subscriptionRepository;
        _applicationRepository = applicationRepository;
    }

    public async Task ProcessDailyChargesAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var activeSubscriptions = await _subscriptionRepository.GetActiveSubscriptionsAsync();

        foreach (var subscription in activeSubscriptions)
        {
            // Проверяем, не создано ли уже начисление за сегодня
            var exists = await _dailyChargeRepository.ExistsForDateAsync(subscription.Id, today);
            if (!exists)
            {
                await CreateChargeForSubscriptionAsync(subscription.Id, today);
            }
        }
    }

    public async Task<DailyCharge> CreateChargeForSubscriptionAsync(Guid subscriptionId, DateOnly date)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId);
        if (subscription == null)
        {
            throw new ArgumentException($"Подписка с ID {subscriptionId} не найдена");
        }

        if (subscription.Status != 0) // Не активна
        {
            throw new ArgumentException("Нельзя создать начисление для неактивной подписки");
        }

        // Проверяем, не создано ли уже начисление за эту дату
        var exists = await _dailyChargeRepository.ExistsForDateAsync(subscriptionId, date);
        if (exists)
        {
            throw new ArgumentException($"Начисление за дату {date} уже существует");
        }

        var application = await _applicationRepository.GetByIdAsync(subscription.ApplicationId);
        if (application == null)
        {
            throw new ArgumentException($"Приложение с ID {subscription.ApplicationId} не найдено");
        }

        var dailyCharge = new DailyCharge
        {
            Id = Guid.NewGuid(),
            ChargeDate = date,
            SubscriptionId = subscriptionId,
            ApplicationId = subscription.ApplicationId,
            Price = application.Price, // Цена за день = цена приложения
            InvoiceId = null // Пока не включено в счет
        };

        return await _dailyChargeRepository.AddAsync(dailyCharge);
    }
}

