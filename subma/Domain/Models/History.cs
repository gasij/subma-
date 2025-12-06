namespace subma.Domain.Models;

/// <summary>
/// Модель истории мест
/// </summary>
public class History
{
    public Guid Id { get; set; }
    public Guid PlaceId { get; set; }
    public DateOnly Start { get; set; }
    public DateOnly End { get; set; }
    public Guid ApplicationId { get; set; }
    public Guid SubscriptionId { get; set; }
    
    // Навигационные свойства
    public Place Place { get; set; } = null!;
    public Application Application { get; set; } = null!;
    public Subscription Subscription { get; set; } = null!;
}

