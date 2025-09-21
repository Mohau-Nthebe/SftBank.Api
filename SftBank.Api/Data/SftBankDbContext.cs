namespace SftBank.Api.Data;

using Microsoft.EntityFrameworkCore;
using SftBank.Api.Domain;

public sealed class SftBankDbContext : DbContext
{
    public SftBankDbContext(DbContextOptions<SftBankDbContext> options) : base(options) { }

    public DbSet<Account> Accounts => Set<Account>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Ensure RowVersion participates in optimistic concurrency
        modelBuilder.Entity<Account>()
            .Property(a => a.RowVersion)
            .IsRowVersion();
    }
}