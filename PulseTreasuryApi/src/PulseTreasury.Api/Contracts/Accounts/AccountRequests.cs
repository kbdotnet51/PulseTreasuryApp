namespace PulseTreasury.Api.Contracts.Accounts
{
    public sealed record CreateAccountRequest(
    string Name,
    string Currency,
    decimal InitialBalance,
    decimal DailyTransferLimit);

    public sealed record AccountOperationRequest(
        decimal Amount,
        string Currency,
        DateTime OccurredAtUtc,
        string Counterparty,
        string Reference,
        string? Note = null);

    public sealed record UpdateDailyLimitRequest(
        decimal DailyTransferLimit,
        string Currency);

    public sealed record TransferRequest(
        Guid DestinationAccountId,
        decimal Amount,
        string Currency,
        DateTime OccurredAtUtc,
        string Counterparty,
        string Reference,
        string? Note = null);
    public sealed record RenameAccountRequest(string NewName);
}
