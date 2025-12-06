namespace subma.Domain.Models;

/// <summary>
/// Модель пиццерии
/// </summary>
public class Place
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    // Навигационные свойства для связей
    public ICollection<SubscriptionItem> SubscriptionItems { get; set; } = new List<SubscriptionItem>();
    public ICollection<History> Histories { get; set; } = new List<History>();
    public ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
}

