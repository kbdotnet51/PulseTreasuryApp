using PulseTreasury.Application.Accounts.Commands.DebitAccount;
using PulseTreasury.Application.Tests.Fakes;
using PulseTreasury.Domain.Entities;
using PulseTreasury.Domain.Exceptions;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Tests.Accounts.Commands
{
    public sealed class DebitAccountCommandHandlerTests
    {
        private static readonly DateTime SampleUtc = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);

        [Fact]
        public async Task HandleAsync_ShouldDebitAccountAndPersist()
        {
            var repo = new FakeTreasuryAccountRepository();
            var uow = new FakeUnitOfWork();
            var account = new TreasuryAccount(
                Guid.NewGuid(),
                "Main EUR",
                "EUR",
                new Money(800m, "EUR"),
                new Money(500m, "EUR"));
            await repo.AddAsync(account);

            var handler = new DebitAccountCommandHandler(repo, uow);
            var command = new DebitAccountCommand(account.Id, 200m, "EUR", SampleUtc, "Supplier", "BILL-1");

            var dto = await handler.HandleAsync(command);

            Assert.Equal("Debit", dto.Type);
            Assert.Equal(200m, dto.Amount);
            Assert.Equal(new Money(600m, "EUR"), account.Balance);
            Assert.Equal(1, uow.SaveChangesCallCount);
        }

        [Fact]
        public async Task HandleAsync_ShouldNotPersist_WhenDomainRejectsDebit()
        {
            var repo = new FakeTreasuryAccountRepository();
            var uow = new FakeUnitOfWork();
            var account = new TreasuryAccount(
                Guid.NewGuid(),
                "Main EUR",
                "EUR",
                new Money(150m, "EUR"),
                new Money(500m, "EUR"));
            await repo.AddAsync(account);

            var handler = new DebitAccountCommandHandler(repo, uow);
            var command = new DebitAccountCommand(account.Id, 300m, "EUR", SampleUtc, "Supplier", "BILL-2");

            await Assert.ThrowsAsync<DomainException>(() => handler.HandleAsync(command));
            Assert.Equal(new Money(150m, "EUR"), account.Balance);
            Assert.Equal(0, uow.SaveChangesCallCount);
        }
    }
}
