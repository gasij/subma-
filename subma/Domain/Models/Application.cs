namespace subma.Domain.Models;

/// <summary>
/// Модель приложения
/// </summary>
public class Application
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// Цена за приложение в месяц
    /// </summary>
    public decimal Price { get; set; }
    
    // Навигационные свойства для связей
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<History> Histories { get; set; } = new List<History>();
    public ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
    public ICollection<DailyCharge> DailyCharges { get; set; } = new List<DailyCharge>();
}

