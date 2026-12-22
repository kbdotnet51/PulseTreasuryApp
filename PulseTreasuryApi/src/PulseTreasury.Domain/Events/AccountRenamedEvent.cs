using PulseTreasury.Domain.Abstractions;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Domain.Events
{
    public sealed record AccountRenamedEvent
        (Guid AccoundId,
        string OldName,
        string NewName,
        DateTime OccuredAtUtc
        ) : IDomainEvent;
}
