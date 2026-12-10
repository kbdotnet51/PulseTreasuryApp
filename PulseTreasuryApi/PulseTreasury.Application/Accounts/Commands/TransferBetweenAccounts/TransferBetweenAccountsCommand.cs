using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Commands.TransferBetweenAccounts
{
    public sealed record TransferBetweenAccountsCommand(
      Guid SourceAccountId,
      Guid DestinationAccountId,
      decimal Amount,
      string Currency,
      DateTime OccurredAtUtc,
      string Counterparty,
      string Reference,
      string? Note = null);
}
