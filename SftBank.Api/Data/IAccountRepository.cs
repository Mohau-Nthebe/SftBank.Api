namespace SftBank.Api.Data;

using SftBank.Api.Domain;

public interface IAccountRepository
{
    Task<Account> GetAsync(long accountId, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}