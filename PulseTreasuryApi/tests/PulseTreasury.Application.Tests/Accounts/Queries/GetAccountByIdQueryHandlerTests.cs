using PulseTreasury.Application.Accounts.Queries.GetAccountById;
using PulseTreasury.Application.Tests.Fakes;
using PulseTreasury.Domain.Entities;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Tests.Accounts.Queries
{
    public sealed class GetAccountByIdQueryHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldReturnDto_WhenAccountExists()
        {
            var repo = new FakeTreasuryAccountRepository();
            var account = new TreasuryAccount(
                Guid.NewGuid(),
                "Operating EUR",
                "EUR",
                new Money(1500m, "EUR"),
                new Money(500m, "EUR"));
            await repo.AddAsync(account);

            var handler = new GetAccountByIdQueryHandler(repo);
            var dto = await handler.HandleAsync(new GetAccountByIdQuery(account.Id));

            Assert.NotNull(dto);
            Assert.Equal(account.Id, dto.Id);
            Assert.Equal("Operating EUR", dto.Name);
            Assert.Equal(1500m, dto.BalanceAmount);
        }

        [Fact]
        public async Task HandleAsync_ShouldReturnNull_WhenAccountDoesNotExist()
        {
            var repo = new FakeTreasuryAccountRepository();
            var handler = new GetAccountByIdQueryHandler(repo);

            var dto = await handler.HandleAsync(new GetAccountByIdQuery(Guid.NewGuid()));

            Assert.Null(dto);
        }
    }
}
