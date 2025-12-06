namespace subma.Domain.Models;

/// <summary>
/// Модель элемента подписки (состав подписки)
/// </summary>
public class SubscriptionItem
{
    public Guid Id { get; set; }
    public Guid PlaceId { get; set; }
    public Guid SubscriptionId { get; set; }
    
    // Навигационные свойства
    public Place Place { get; set; } = null!;
    public Subscription Subscription { get; set; } = null!;
}

