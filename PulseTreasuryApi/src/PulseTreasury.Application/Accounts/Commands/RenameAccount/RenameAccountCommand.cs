using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Commands.RenameAccount
{
    public sealed record RenameAccountCommand(Guid id, string newName);
}
