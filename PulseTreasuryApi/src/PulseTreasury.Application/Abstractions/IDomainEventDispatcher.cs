using PulseTreasury.Domain.Abstractions;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Abstractions
{
    public interface IDomainEventDispatcher
    {
        Task DispatchAsync
            (IEnumerable<IDomainEvent> events,
            CancellationToken cancellationToken = default);
    }
}
