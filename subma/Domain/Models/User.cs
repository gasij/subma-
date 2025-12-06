namespace subma.Domain.Models;

/// <summary>
/// Модель пользователя системы
/// </summary>
public class User
{
    public Guid Id { get; set; }
    
    // Навигационные свойства для связей
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}

