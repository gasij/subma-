namespace subma.Domain.Models;

/// <summary>
/// Модель подписки
/// Подписка работает по принципу ежедневного начисления стоимости
/// </summary>
public class Subscription
{
    public Guid Id { get; set; }
    
    /// <summary>
    /// Дата активации подписки
    /// </summary>
    public DateTime Start { get; set; }
    
    /// <summary>
    /// Дата последней приостановки (если подписка приостановлена)
    /// </summary>
    public DateTime? PausedAt { get; set; }
    
    /// <summary>
    /// Дата последнего возобновления (после приостановки)
    /// </summary>
    public DateTime? ResumedAt { get; set; }
    
    /// <summary>
    /// Статус подписки: 0 - Активная, 1 - Приостановлена, 2 - Отмененная, 3 - Заблокированная за неуплату
    /// </summary>
    public int Status { get; set; }
    
    public Guid UserId { get; set; }
    public Guid ApplicationId { get; set; }
    
    // Навигационные свойства
    public User User { get; set; } = null!;
    public Application Application { get; set; } = null!;
    public ICollection<SubscriptionItem> SubscriptionItems { get; set; } = new List<SubscriptionItem>();
    public ICollection<History> Histories { get; set; } = new List<History>();
    public ICollection<DailyCharge> DailyCharges { get; set; } = new List<DailyCharge>();
}

