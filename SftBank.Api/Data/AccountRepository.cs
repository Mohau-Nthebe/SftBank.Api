namespace SftBank.Api.Data;

using Microsoft.EntityFrameworkCore;
using SftBank.Api.Domain;
using SftBank.Api.Errors;

public sealed class AccountRepository : IAccountRepository
{
    private readonly SftBankDbContext _db;

    public AccountRepository(SftBankDbContext db) => _db = db;

    public async Task<Account> GetAsync(long accountId, CancellationToken ct)
    {
        var account = await _db.Accounts
            .SingleOrDefaultAsync(a => a.Id == accountId, ct);

        return account ?? throw new NotFoundException($"Account {accountId} not found.");
    }

    public Task SaveAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
}