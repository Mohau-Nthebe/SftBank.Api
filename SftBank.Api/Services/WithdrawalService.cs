namespace SftBank.Api.Services;

using System;
using System.Threading;
using System.Threading.Tasks;
using SftBank.Api.Contracts;
using SftBank.Api.Data;
using SftBank.Api.Errors;
using SftBank.Api.Messaging;

public sealed class WithdrawalService : IWithdrawalService
{
    private readonly IAccountRepository _repo;
    private readonly IEventPublisher _publisher;

    public WithdrawalService(IAccountRepository repo, IEventPublisher publisher)
    {
        _repo = repo;
        _publisher = publisher;
    }

    public async Task WithdrawAsync(long accountId, decimal amount, CancellationToken ct)
    {
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");

        var account = await _repo.GetAsync(accountId, ct);

        if (account.Balance < amount)
            throw new InsufficientFundsException($"Insufficient funds for account {accountId}.");

        account.Balance -= amount;

        await _repo.SaveAsync(ct);

        var evt = new WithdrawalEvent(accountId, amount, "SUCCESS");
        await _publisher.PublishWithdrawalAsync(evt, ct);
    }
}