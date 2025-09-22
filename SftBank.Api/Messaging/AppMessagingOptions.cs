namespace SftBank.Api.Messaging;

public sealed class AppMessagingOptions
{
    public string AwsRegion { get; init; } = string.Empty;
    public string WithdrawalTopicArn { get; init; } = string.Empty;
    public string AwsAccessKey { get; init; } = string.Empty;   // sample in config
    public string AwsSecretKey { get; init; } = string.Empty;   // sample in config
}