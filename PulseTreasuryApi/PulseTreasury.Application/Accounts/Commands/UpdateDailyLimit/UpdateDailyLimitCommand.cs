using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Commands.UpdateDailyLimit
{
    public sealed record UpdateDailyLimitCommand(
     Guid AccountId,
     decimal NewDailyLimit,
     string Currency);
}
