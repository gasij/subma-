namespace subma.Domain.Models;

/// <summary>
/// Модель счета
/// </summary>
public class Invoice
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreateAt { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    
    // Навигационные свойства
    public User User { get; set; } = null!;
    public ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
    public ICollection<DailyCharge> DailyCharges { get; set; } = new List<DailyCharge>();
}

