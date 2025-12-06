namespace subma.Domain.Models;

/// <summary>
/// Модель элемента счета (состав счета)
/// Хранит информацию о начислениях за подписку за месяц
/// </summary>
public class InvoiceItem
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public Guid PlaceId { get; set; }
    public Guid InvoiceId { get; set; }
    
    /// <summary>
    /// Количество дней использования в этом месяце
    /// </summary>
    public int DaysCount { get; set; }
    
    /// <summary>
    /// Цена за день
    /// </summary>
    public decimal PricePerDay { get; set; }
    
    /// <summary>
    /// Общая стоимость (DaysCount * PricePerDay)
    /// </summary>
    public decimal Price { get; set; }
    
    // Навигационные свойства
    public Application Application { get; set; } = null!;
    public Place Place { get; set; } = null!;
    public Invoice Invoice { get; set; } = null!;
}

