using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.DTOs
{
    public sealed record TreasuryAccountDto(
     Guid Id,
     string Name,
     string Currency,
     decimal BalanceAmount,
     decimal DailyTransferLimitAmount);
}
