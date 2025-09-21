namespace SftBank.Api.Errors;

public sealed class InsufficientFundsException : Exception
{
    public InsufficientFundsException(string message) : base(message) { }
}