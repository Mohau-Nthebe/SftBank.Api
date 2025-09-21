namespace SftBank.Api.Messaging;

using System.Text.Json;
using Amazon;
using Amazon.Runtime;
using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SftBank.Api.Contracts;

public sealed class SnsEventPublisher : IEventPublisher
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IAmazonSimpleNotificationService _sns;
    private readonly AppMessagingOptions _opts;
    private readonly ILogger<SnsEventPublisher> _log;

    public SnsEventPublisher(IOptions<AppMessagingOptions> opts, ILogger<SnsEventPublisher> log)
    {
        _opts = opts.Value;
        _log = log;

        var region = RegionEndpoint.GetBySystemName(_opts.AwsRegion);

        // Dev: use sample keys if present. Prod: rely on default credential chain (IRSA / env).
        if (!string.IsNullOrWhiteSpace(_opts.AwsAccessKey) &&
            !string.IsNullOrWhiteSpace(_opts.AwsSecretKey))
        {
            var creds = new BasicAWSCredentials(_opts.AwsAccessKey, _opts.AwsSecretKey);
            _sns = new AmazonSimpleNotificationServiceClient(creds, region);
        }
        else
        {
            _sns = new AmazonSimpleNotificationServiceClient(region);
        }
    }

    public async Task PublishWithdrawalAsync(WithdrawalEvent evt, CancellationToken ct)
    {
        var payload = JsonSerializer.Serialize(evt, JsonOptions);

        var request = new PublishRequest
        {
            TopicArn = _opts.WithdrawalTopicArn,
            Message  = payload
        };

        var resp = await _sns.PublishAsync(request, ct);

        // MessageId logged for traceability
        _log.LogInformation("SNS publish OK. Topic={Topic} MessageId={MessageId} AccountId={AccountId} Amount={Amount}",
            _opts.WithdrawalTopicArn, resp.MessageId, evt.AccountId, evt.Amount);
    }
}