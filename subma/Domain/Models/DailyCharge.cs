namespace subma.Domain.Models;

/// <summary>
/// Модель ежедневного начисления за подписку
/// Создается каждый день, когда подписка активна
/// </summary>
public class DailyCharge
{
    public Guid Id { get; set; }
    
    /// <summary>
    /// Дата начисления
    /// </summary>
    public DateOnly ChargeDate { get; set; }
    
    /// <summary>
    /// ID подписки
    /// </summary>
    public Guid SubscriptionId { get; set; }
    
    /// <summary>
    /// ID приложения
    /// </summary>
    public Guid ApplicationId { get; set; }
    
    /// <summary>
    /// Стоимость за день (берется из Application.Price)
    /// </summary>
    public decimal Price { get; set; }
    
    /// <summary>
    /// Уже включено в счет (InvoiceId)
    /// </summary>
    public Guid? InvoiceId { get; set; }
    
    // Навигационные свойства
    public Subscription Subscription { get; set; } = null!;
    public Application Application { get; set; } = null!;
    public Invoice? Invoice { get; set; }
}

