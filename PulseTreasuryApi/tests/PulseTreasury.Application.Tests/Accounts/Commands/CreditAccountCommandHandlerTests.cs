using PulseTreasury.Application.Accounts.Commands.CreditAccount;
using PulseTreasury.Application.Tests.Fakes;
using PulseTreasury.Domain.Entities;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Tests.Accounts.Commands
{
    public sealed class CreditAccountCommandHandlerTests
    {
        private static readonly DateTime SampleUtc = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);

        [Fact]
        public async Task HandleAsync_ShouldCreditAccountAndPersist()
        {
            var repo = new FakeTreasuryAccountRepository();
            var uow = new FakeUnitOfWork();
            var account = new TreasuryAccount(
                Guid.NewGuid(),
                "Main EUR",
                "EUR",
                new Money(500m, "EUR"),
                new Money(1000m, "EUR"));
            await repo.AddAsync(account);

            var handler = new CreditAccountCommandHandler(repo, uow);
            var command = new CreditAccountCommand(account.Id, 250m, "EUR", SampleUtc, "Client A", "INV-10");

            var dto = await handler.HandleAsync(command);

            Assert.Equal("Credit", dto.Type);
            Assert.Equal(250m, dto.Amount);
            Assert.Equal(new Money(750m, "EUR"), account.Balance);
            Assert.Equal(1, uow.SaveChangesCallCount);
        }

        [Fact]
        public async Task HandleAsync_ShouldThrowNotFound_WhenAccountMissing()
        {
            var repo = new FakeTreasuryAccountRepository();
            var uow = new FakeUnitOfWork();
            var handler = new CreditAccountCommandHandler(repo, uow);

            var command = new CreditAccountCommand(Guid.NewGuid(), 100m, "EUR", SampleUtc, "Client A", "INV-11");

            await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.HandleAsync(command));
            Assert.Equal(0, uow.SaveChangesCallCount);
        }
    }
}
