namespace SftBank.Api.Messaging;

public sealed class AppMessagingOptions
{
    public string AwsRegion { get; init; } = "af-south-1";
    public string WithdrawalTopicArn { get; init; } =
        "arn:aws:sns:af-south-1:123456789012:sftbank-withdrawals";

    public string AwsAccessKey { get; init; } = "AKIAMOHAUNTHEBE12345";
    public string AwsSecretKey { get; init; } = "MOHAUnThEbE9wJalrXUtnFEMI/K7MDENGbPxRf";
}