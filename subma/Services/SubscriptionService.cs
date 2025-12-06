using subma.Data.Repositories;
using subma.Domain.Models;

namespace subma.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IUserRepository _userRepository;
    private readonly IApplicationRepository _applicationRepository;

    public SubscriptionService(
        ISubscriptionRepository subscriptionRepository,
        IUserRepository userRepository,
        IApplicationRepository applicationRepository)
    {
        _subscriptionRepository = subscriptionRepository;
        _userRepository = userRepository;
        _applicationRepository = applicationRepository;
    }

    public async Task<Subscription?> GetSubscriptionByIdAsync(Guid id)
    {
        return await _subscriptionRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Subscription>> GetAllSubscriptionsAsync()
    {
        return await _subscriptionRepository.GetAllAsync();
    }

    public async Task<IEnumerable<Subscription>> GetSubscriptionsByUserIdAsync(Guid userId)
    {
        return await _subscriptionRepository.GetByUserIdAsync(userId);
    }

    public async Task<IEnumerable<Subscription>> GetActiveSubscriptionsAsync()
    {
        return await _subscriptionRepository.GetActiveSubscriptionsAsync();
    }

    public async Task<Subscription> CreateSubscriptionAsync(Subscription subscription)
    {
        // Валидация бизнес-правил
        if (subscription.Status < 0 || subscription.Status > 3)
        {
            throw new ArgumentException("Некорректный статус подписки. Допустимые значения: 0 (Активная), 1 (Приостановлена), 2 (Отмененная), 3 (Заблокированная)");
        }

        // Проверка существования связанных сущностей
        var user = await _userRepository.GetByIdAsync(subscription.UserId);
        if (user == null)
        {
            throw new ArgumentException($"Пользователь с ID {subscription.UserId} не найден");
        }

        var application = await _applicationRepository.GetByIdAsync(subscription.ApplicationId);
        if (application == null)
        {
            throw new ArgumentException($"Приложение с ID {subscription.ApplicationId} не найдено");
        }

        if (subscription.Id == Guid.Empty)
        {
            subscription.Id = Guid.NewGuid();
        }

        // Устанавливаем дату начала, если не указана
        if (subscription.Start == default)
        {
            subscription.Start = DateTime.UtcNow;
        }

        // Если статус не указан, устанавливаем "Активная"
        subscription.Status = 0; // Активная
        subscription.PausedAt = null;
        subscription.ResumedAt = null;

        return await _subscriptionRepository.AddAsync(subscription);
    }

    public async Task UpdateSubscriptionAsync(Subscription subscription)
    {
        if (subscription.Status < 0 || subscription.Status > 3)
        {
            throw new ArgumentException("Некорректный статус подписки. Допустимые значения: 0 (Активная), 1 (Приостановлена), 2 (Отмененная), 3 (Заблокированная)");
        }

        var existingSubscription = await _subscriptionRepository.GetByIdAsync(subscription.Id);
        if (existingSubscription == null)
        {
            throw new ArgumentException($"Подписка с ID {subscription.Id} не найдена");
        }

        await _subscriptionRepository.UpdateAsync(subscription);
    }

    public async Task DeleteSubscriptionAsync(Guid id)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(id);
        if (subscription == null)
        {
            throw new ArgumentException($"Подписка с ID {id} не найдена");
        }

        await _subscriptionRepository.DeleteAsync(subscription);
    }

    public async Task<Subscription> PauseSubscriptionAsync(Guid id)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(id);
        if (subscription == null)
        {
            throw new ArgumentException($"Подписка с ID {id} не найдена");
        }

        if (subscription.Status == 1) // Уже приостановлена
        {
            throw new ArgumentException("Подписка уже приостановлена");
        }

        if (subscription.Status != 0) // Не активна
        {
            throw new ArgumentException("Можно приостановить только активную подписку");
        }

        subscription.PausedAt = DateTime.UtcNow;
        subscription.Status = 1; // Приостановлена

        await _subscriptionRepository.UpdateAsync(subscription);
        return subscription;
    }

    public async Task<Subscription> ResumeSubscriptionAsync(Guid id)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(id);
        if (subscription == null)
        {
            throw new ArgumentException($"Подписка с ID {id} не найдена");
        }

        if (subscription.Status != 1) // Не приостановлена
        {
            throw new ArgumentException("Можно возобновить только приостановленную подписку");
        }

        subscription.ResumedAt = DateTime.UtcNow;
        subscription.PausedAt = null;
        subscription.Status = 0; // Активная

        await _subscriptionRepository.UpdateAsync(subscription);
        return subscription;
    }
}
