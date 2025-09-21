namespace SftBank.Api.Messaging;

using System.Threading;
using System.Threading.Tasks;
using SftBank.Api.Contracts;

public interface IEventPublisher
{
    Task PublishWithdrawalAsync(WithdrawalEvent evt, CancellationToken ct);
}