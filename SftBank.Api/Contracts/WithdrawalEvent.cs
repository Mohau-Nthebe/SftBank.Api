namespace SftBank.Api.Contracts;

public sealed record WithdrawalEvent(long AccountId, decimal Amount, string Status);