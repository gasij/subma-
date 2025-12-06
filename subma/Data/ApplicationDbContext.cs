using Microsoft.EntityFrameworkCore;
using subma.Domain.Models;

namespace subma.Data;

/// <summary>
/// Контекст базы данных приложения
/// Настраивает все сущности и их связи согласно схеме БД
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets для всех сущностей
    public DbSet<User> Users { get; set; }
    public DbSet<Place> Places { get; set; }
    public DbSet<Application> Applications { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<SubscriptionItem> SubscriptionItems { get; set; }
    public DbSet<History> Histories { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceItem> InvoiceItems { get; set; }
    public DbSet<DailyCharge> DailyCharges { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Настройка User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        // Настройка Place
        modelBuilder.Entity<Place>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
        });

        // Настройка Application
        modelBuilder.Entity<Application>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Price).HasPrecision(18, 2);
        });

        // Настройка Subscription
        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            
            // Внешние ключи
            entity.HasOne(e => e.User)
                .WithMany(u => u.Subscriptions)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Application)
                .WithMany(a => a.Subscriptions)
                .HasForeignKey(e => e.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Индексы для оптимизации запросов
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.ApplicationId);
            entity.HasIndex(e => e.Status);
        });

        // Настройка DailyCharge
        modelBuilder.Entity<DailyCharge>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Price).HasPrecision(18, 2);

            entity.HasOne(e => e.Subscription)
                .WithMany(s => s.DailyCharges)
                .HasForeignKey(e => e.SubscriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Application)
                .WithMany()
                .HasForeignKey(e => e.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Invoice)
                .WithMany()
                .HasForeignKey(e => e.InvoiceId)
                .OnDelete(DeleteBehavior.SetNull);

            // Уникальный индекс: одна запись на подписку на дату
            entity.HasIndex(e => new { e.SubscriptionId, e.ChargeDate }).IsUnique();
            entity.HasIndex(e => e.ChargeDate);
            entity.HasIndex(e => e.InvoiceId);
        });

        // Настройка SubscriptionItem
        modelBuilder.Entity<SubscriptionItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(e => e.Place)
                .WithMany(p => p.SubscriptionItems)
                .HasForeignKey(e => e.PlaceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Subscription)
                .WithMany(s => s.SubscriptionItems)
                .HasForeignKey(e => e.SubscriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.SubscriptionId);
            entity.HasIndex(e => e.PlaceId);
        });

        // Настройка History
        modelBuilder.Entity<History>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(e => e.Place)
                .WithMany(p => p.Histories)
                .HasForeignKey(e => e.PlaceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Application)
                .WithMany(a => a.Histories)
                .HasForeignKey(e => e.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Subscription)
                .WithMany(s => s.Histories)
                .HasForeignKey(e => e.SubscriptionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.PlaceId);
            entity.HasIndex(e => e.ApplicationId);
            entity.HasIndex(e => e.SubscriptionId);
        });

        // Настройка Invoice
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(e => e.User)
                .WithMany(u => u.Invoices)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => new { e.Year, e.Month });
        });

        // Настройка InvoiceItem
        modelBuilder.Entity<InvoiceItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Price).HasPrecision(18, 2);
            entity.Property(e => e.PricePerDay).HasPrecision(18, 2);

            entity.HasOne(e => e.Application)
                .WithMany(a => a.InvoiceItems)
                .HasForeignKey(e => e.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Place)
                .WithMany(p => p.InvoiceItems)
                .HasForeignKey(e => e.PlaceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Invoice)
                .WithMany(i => i.InvoiceItems)
                .HasForeignKey(e => e.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.InvoiceId);
        });
    }
}

