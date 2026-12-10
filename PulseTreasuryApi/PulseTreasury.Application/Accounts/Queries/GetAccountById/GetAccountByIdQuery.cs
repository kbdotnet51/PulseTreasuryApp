using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Queries.GetAccountById
{
    public sealed record GetAccountByIdQuery(Guid AccountId);
}
