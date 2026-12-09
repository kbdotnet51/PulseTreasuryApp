using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Commands.CreateAccount
{
    public sealed record CreateAccountCommand(
    string Name,
    string Currency,
    decimal InitialBalance,
    decimal DailyTransferLimit);
}
