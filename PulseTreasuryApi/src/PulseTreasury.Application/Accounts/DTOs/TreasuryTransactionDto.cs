using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.DTOs
{
    public sealed record TreasuryTransactionDto(
    Guid Id,
    DateTime OccurredAtUtc,
    string Type,
    decimal Amount,
    string Currency,
    string Counterparty,
    string Reference,
    string? Note);
}
