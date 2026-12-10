using PulseTreasury.Application.Accounts.Commands.UpdateDailyLimit;
using PulseTreasury.Application.Tests.Fakes;
using PulseTreasury.Domain.Entities;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Tests.Accounts.Commands
{
    public sealed class UpdateDailyLimitCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldUpdateDailyLimitAndPersist()
        {
            var repo = new FakeTreasuryAccountRepository();
            var uow = new FakeUnitOfWork();
            var account = new TreasuryAccount(
                Guid.NewGuid(),
                "Main EUR",
                "EUR",
                new Money(1000m, "EUR"),
                new Money(500m, "EUR"));
            await repo.AddAsync(account);

            var handler = new UpdateDailyLimitCommandHandler(repo, uow);
            var result = await handler.HandleAsync(new UpdateDailyLimitCommand(account.Id, 1200m, "EUR"));

            Assert.Equal(1200m, result.DailyTransferLimitAmount);
            Assert.Equal(new Money(1200m, "EUR"), account.DailyTransferLimit);
            Assert.Equal(1, uow.SaveChangesCallCount);
        }
    }
}
