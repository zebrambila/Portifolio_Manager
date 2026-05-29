using Microsoft.EntityFrameworkCore;
using PortfolioManager.Domain.Entities;
using PortfolioManager.Domain.Enums;

namespace PortfolioManager.Infra.Persistence.Contexts;

/// <summary>
/// Entity Framework Core database context for the Portfolio Manager application.
/// Manages all entity mappings and database operations.
/// </summary>
/// 
/// ﻿// docker run --name DB_Postgres -e POSTGRES_PASSWORD=postgres -p 5432:5432 -d postgres
/// 
/// Database=db_investiment;User Id=postgres;Password=postgres;"
public class PortfolioManagerDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PortfolioManagerDbContext"/> class.
    /// </summary>
    /// <param name="options">The context options.</param>
    public PortfolioManagerDbContext(DbContextOptions<PortfolioManagerDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Gets or sets the asset transactions table.
    /// </summary>
    public DbSet<AssetTransaction> AssetTransactions { get; set; } = null!;

    /// <summary>
    /// Gets or sets the dividends table.
    /// </summary>
    public DbSet<Dividend> Dividends { get; set; } = null!;

    /// <summary>
    /// Gets or sets the daily prices table.
    /// </summary>
    public DbSet<DailyPrice> DailyPrices { get; set; } = null!;

    /// <summary>
    /// Configures the model mappings for the database.
    /// </summary>
    /// <param name="modelBuilder">The model builder.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure AssetTransaction entity mapping
        modelBuilder.Entity<AssetTransaction>(entity =>
        {
            entity.ToTable("asset_transactions");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .IsRequired();

            entity.Property(e => e.Ticker)
                .HasColumnName("ticker")
                .HasMaxLength(10)
                .IsRequired();

            entity.Property(e => e.OperationSide)
                .HasColumnName("operation_side")
                .IsRequired()
                .HasConversion<int>();

            entity.Property(e => e.Quantity)
                .HasColumnName("quantity")
                .HasPrecision(18, 4)
                .IsRequired();

            entity.Property(e => e.Price)
                .HasColumnName("price")
                .HasPrecision(18, 6)
                .IsRequired();

            entity.Property(e => e.Custody)
                .HasColumnName("custody")
                .IsRequired()
                .HasConversion<int>();

            entity.Property(e => e.IsDeleted)
                .HasColumnName("is_deleted")
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.CreatedBy)
                .HasColumnName("created_by")
                .HasMaxLength(50)
                .IsRequired(false);

            // Index for faster ticker lookups
            entity.HasIndex(e => e.Ticker)
                .HasDatabaseName("idx_asset_transactions_ticker");

            // Index for soft delete queries
            entity.HasIndex(e => e.IsDeleted)
                .HasDatabaseName("idx_asset_transactions_is_deleted");
        });

        // Configure Dividend entity mapping
        modelBuilder.Entity<Dividend>(entity =>
        {
            entity.ToTable("dividends");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .IsRequired();

            entity.Property(e => e.Ticker)
                .HasColumnName("ticker")
                .HasMaxLength(10)
                .IsRequired();

            entity.Property(e => e.PaymentDate)
                .HasColumnName("payment_date")
                .IsRequired();

            entity.Property(e => e.DividendValue)
                .HasColumnName("dividend_value")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(e => e.IsDeleted)
                .HasColumnName("is_deleted")
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.CreatedBy)
                .HasColumnName("created_by")
                .HasMaxLength(50)
                .IsRequired(false);

            // Index for faster ticker lookups
            entity.HasIndex(e => e.Ticker)
                .HasDatabaseName("idx_dividends_ticker");

            // Index for soft delete queries
            entity.HasIndex(e => e.IsDeleted)
                .HasDatabaseName("idx_dividends_is_deleted");
        });

        // Configure DailyPrice entity mapping
        modelBuilder.Entity<DailyPrice>(entity =>
        {
            entity.ToTable("daily_prices");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .IsRequired();

            entity.Property(e => e.Ticker)
                .HasColumnName("ticker")
                .HasMaxLength(10)
                .IsRequired();

            entity.Property(e => e.ClosingDate)
                .HasColumnName("closing_date")
                .IsRequired();

            entity.Property(e => e.ClosingValue)
                .HasColumnName("closing_value")
                .HasPrecision(18, 6)
                .IsRequired();

            entity.Property(e => e.IsDeleted)
                .HasColumnName("is_deleted")
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.CreatedBy)
                .HasColumnName("created_by")
                .HasMaxLength(50)
                .IsRequired(false);

            // Unique constraint: one price per ticker per day
            entity.HasIndex(e => new { e.Ticker, e.ClosingDate })
                .IsUnique()
                .HasDatabaseName("idx_daily_prices_ticker_date_unique");

            // Index for faster ticker lookups
            entity.HasIndex(e => e.Ticker)
                .HasDatabaseName("idx_daily_prices_ticker");

            // Index for date range queries
            entity.HasIndex(e => e.ClosingDate)
                .HasDatabaseName("idx_daily_prices_closing_date");

            // Index for soft delete queries
            entity.HasIndex(e => e.IsDeleted)
                .HasDatabaseName("idx_daily_prices_is_deleted");
        });
    }
}
