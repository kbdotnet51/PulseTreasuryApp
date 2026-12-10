using PulseTreasury.Application.Accounts.Commands.CreateAccount;
using PulseTreasury.Application.Tests.Fakes;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Tests.Accounts.Commands
{
    public sealed class CreateAccountCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldCreateAccountAndPersist()
        {
            var repo = new FakeTreasuryAccountRepository();
            var uow = new FakeUnitOfWork();
            var handler = new CreateAccountCommandHandler(repo, uow);

            var command = new CreateAccountCommand("Operating EUR", "eur", 1500m, 500m);

            var result = await handler.HandleAsync(command);

            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.Equal("Operating EUR", result.Name);
            Assert.Equal("EUR", result.Currency);
            Assert.Equal(1500m, result.BalanceAmount);
            Assert.Equal(500m, result.DailyTransferLimitAmount);
            Assert.Equal(1, uow.SaveChangesCallCount);
            Assert.True(repo.Accounts.ContainsKey(result.Id));
        }
    }
}
