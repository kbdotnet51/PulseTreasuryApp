using Microsoft.EntityFrameworkCore;

using PulseTreasury.Application.Abstractions;
using PulseTreasury.Domain.Abstractions;
using PulseTreasury.Domain.Entities;

using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace PulseTreasury.Infrastructure.Persistence
{
    public sealed class UnitOfWork(PulseTreasuryDbContext context, IDomainEventDispatcher domainEventDispatcher) : IUnitOfWork
    {
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // 1. Récupérer les entités qui ont des événements
            var entities = context.ChangeTracker
                .Entries<TreasuryAccount>()
                .Select(entry => entry.Entity)
                .Where(entity => entity.DomainEvents.Count > 0)
                .ToList();

            // 2. Extraire les événements
            var domainEvents = entities
                .SelectMany(entity => entity.DomainEvents)
                .ToList();

            // 3. Sauvegarder en base
            var rowsAffected = await context.SaveChangesAsync(cancellationToken);

            // 4. Dispatcher et vider les événements
            if (domainEvents.Count > 0)
            {
                await domainEventDispatcher.DispatchAsync(domainEvents, cancellationToken);
                entities.ForEach(entity => entity.ClearDomainEvent());
            }

            return rowsAffected;
        }
    }
}
