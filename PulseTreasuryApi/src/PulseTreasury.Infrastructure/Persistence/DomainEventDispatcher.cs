using Microsoft.Extensions.Logging;

using PulseTreasury.Application.Abstractions;
using PulseTreasury.Domain.Abstractions;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Infrastructure.Persistence
{
    public sealed class DomainEventDispatcher(ILogger<DomainEventDispatcher> logger) : IDomainEventDispatcher
    {
        public Task DispatchAsync
            (IEnumerable<IDomainEvent> domainEvents,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(domainEvents);

            foreach (var domainEvent in domainEvents)
            {
                cancellationToken.ThrowIfCancellationRequested();
                logger.LogInformation(
                    "Domain event dispatched: {EventType} at {OccurredAtUtc}",
                    domainEvent.GetType().Name,
                    domainEvent.OccuredAtUtc);
            }

            return Task.CompletedTask;
        }
    }
}