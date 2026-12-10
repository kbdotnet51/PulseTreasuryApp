using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Queries.GetAccountTransactions
{
    public sealed record GetAccountTransactionsQuery(Guid AccountId);
}
