namespace SftBank.Api.Services;

using System.Threading;
using System.Threading.Tasks;

public interface IWithdrawalService
{
    Task WithdrawAsync(long accountId, decimal amount, CancellationToken ct);
}