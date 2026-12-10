using PulseTreasury.Application.Accounts.Commands.TransferBetweenAccounts;
using PulseTreasury.Application.Tests.Fakes;
using PulseTreasury.Domain.Entities;
using PulseTreasury.Domain.Exceptions;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Tests.Accounts.Commands
{
    public sealed class TransferBetweenAccountsCommandHandlerTests
    {
        private static readonly DateTime SampleUtc = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);

        [Fact]
        public async Task HandleAsync_ShouldTransferFundsBetweenAccounts()
        {
            var repo = new FakeTreasuryAccountRepository();
            var uow = new FakeUnitOfWork();

            var source = new TreasuryAccount(
                Guid.NewGuid(),
                "Source",
                "EUR",
                new Money(1000m, "EUR"),
                new Money(600m, "EUR"));
            var destination = new TreasuryAccount(
                Guid.NewGuid(),
                "Destination",
                "EUR",
                new Money(200m, "EUR"),
                new Money(600m, "EUR"));

            await repo.AddAsync(source);
            await repo.AddAsync(destination);

            var handler = new TransferBetweenAccountsCommandHandler(repo, uow);
            var command = new TransferBetweenAccountsCommand(
                source.Id,
                destination.Id,
                300m,
                "EUR",
                SampleUtc,
                "Sweep",
                "SWP-1");

            var dto = await handler.HandleAsync(command);

            Assert.Equal("Debit", dto.Type);
            Assert.Equal(new Money(700m, "EUR"), source.Balance);
            Assert.Equal(new Money(500m, "EUR"), destination.Balance);
            Assert.Equal(1, uow.SaveChangesCallCount);
        }

        [Fact]
        public async Task HandleAsync_ShouldNotCreditDestination_WhenSourceDebitFails()
        {
            var repo = new FakeTreasuryAccountRepository();
            var uow = new FakeUnitOfWork();

            var source = new TreasuryAccount(
                Guid.NewGuid(),
                "Source",
                "EUR",
                new Money(100m, "EUR"),
                new Money(600m, "EUR"));
            var destination = new TreasuryAccount(
                Guid.NewGuid(),
                "Destination",
                "EUR",
                new Money(200m, "EUR"),
                new Money(600m, "EUR"));

            await repo.AddAsync(source);
            await repo.AddAsync(destination);

            var handler = new TransferBetweenAccountsCommandHandler(repo, uow);
            var command = new TransferBetweenAccountsCommand(
                source.Id,
                destination.Id,
                250m,
                "EUR",
                SampleUtc,
                "Sweep",
                "SWP-2");

            await Assert.ThrowsAsync<DomainException>(() => handler.HandleAsync(command));
            Assert.Equal(new Money(100m, "EUR"), source.Balance);
            Assert.Equal(new Money(200m, "EUR"), destination.Balance);
            Assert.Equal(0, uow.SaveChangesCallCount);
        }
    }
}
