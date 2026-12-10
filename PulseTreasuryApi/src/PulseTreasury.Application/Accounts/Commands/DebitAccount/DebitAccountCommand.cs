using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Commands.DebitAccount
{
    public sealed record DebitAccountCommand(
     Guid AccountId,
     decimal Amount,
     string Currency,
     DateTime OccurredAtUtc,
     string Counterparty,
     string Reference,
     string? Note = null);
}
