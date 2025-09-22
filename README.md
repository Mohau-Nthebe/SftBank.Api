# SftBank.Api

A Web API written in C# showing how a withdrawal flow could look, with events sent to AWS SNS.

### Stack
- .NET 7
- Entity Framework Core (for data access)
- AWS SDK for SNS

### Considerations
- Structural flow: controller → service → repository → publisher
- Exceptions are mapped to HTTP status codes (400, 404, 409, 500)
- AWS region and topic are config-driven, sample keys included only for demonstration purposes
- In a real setup, secrets would come from Rancher or IAM roles, not config

