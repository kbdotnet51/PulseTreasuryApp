using FluentAssertions;

using Microsoft.EntityFrameworkCore;

using PulseTreasury.Application.Abstractions;
using PulseTreasury.Domain.Abstractions;
using PulseTreasury.Domain.Entities;
using PulseTreasury.Domain.Events;
using PulseTreasury.Domain.ValueObjects;
using PulseTreasury.Infrastructure.Persistence;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Infrastructure.Tests
{
    public class UnitOfWorkDomainEventsTests
    {
        private sealed class SpyDomainEventDispatcher : IDomainEventDispatcher
        {
            public List<IDomainEvent> DispatchedEvents { get; } = [];

            public Task DispatchAsync(
                IEnumerable<IDomainEvent> domainEvents,
                CancellationToken cancellationToken = default)
            {
                DispatchedEvents.AddRange(domainEvents);
                return Task.CompletedTask;
            }
        }

        [Fact]
        public async Task SaveChangesAsync_Should_Dispatch_DomainEvents_And_Clear_Them()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<PulseTreasuryDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new PulseTreasuryDbContext(options);
            var dispatcher = new SpyDomainEventDispatcher();
            var unitOfWork = new UnitOfWork(context, dispatcher);

            var account = new TreasuryAccount(
            Guid.NewGuid(),
            "Main account EUR",
            "EUR",
            new Money(1000m, "EUR"),
            new Money(500m, "EUR"));

            context.TreasuryAccounts.Add(account);
            await context.SaveChangesAsync();

            var occurredAt = new DateTime(2026, 12, 29, 13, 0, 0, DateTimeKind.Utc);
            account.Rename("Operating Treasury", occurredAt);

            account.DomainEvents.Should().ContainSingle();

            // Act - 1er appel : collecte, sauvegarde, dispatch et nettoyage
            await unitOfWork.SaveChangesAsync();

            // Assert après 1er appel
            dispatcher.DispatchedEvents.Should().ContainSingle()
                .Which.Should().BeOfType<AccountRenamedEvent>();
            account.DomainEvents.Should().BeEmpty();

            // Act - 2e appel : aucun rejeu d'événement
            await unitOfWork.SaveChangesAsync();

            // Assert après 2e appel
            dispatcher.DispatchedEvents.Should().HaveCount(1);
        }
    }
}
