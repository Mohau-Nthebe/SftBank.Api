namespace SftBank.Api.Contracts;

public sealed record WithdrawRequest (long AccountId, decimal Amount);