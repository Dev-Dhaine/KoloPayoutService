using Microsoft.EntityFrameworkCore;
using KoloPayoutService.Models;

namespace KoloPayoutService.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Models.Merchant> Merchants => Set<Models.Merchant>();
    public DbSet<Models.BankAccount> BankAccounts => Set<Models.BankAccount>();
    public DbSet<Models.Wallet> Wallets => Set<Models.Wallet>();
    public DbSet<Models.AuditLog> AuditLogs => Set<Models.AuditLog>();

    public DbSet<Models.Payout> Payouts => Set<Models.Payout>();
    public DbSet<Models.IdempotencyRecord> IdempotencyRecords => Set<Models.IdempotencyRecord>();
    public DbSet<Models.LedgerEntry> LedgerEntries => Set<Models.LedgerEntry>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Money>().HaveConversion<MoneyConverter>();
    }

}
