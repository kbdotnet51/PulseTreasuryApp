using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Domain.Abstractions
{
    public interface IDomainEvent
    {
        DateTime OccuredAtUtc { get; }
    }
}
