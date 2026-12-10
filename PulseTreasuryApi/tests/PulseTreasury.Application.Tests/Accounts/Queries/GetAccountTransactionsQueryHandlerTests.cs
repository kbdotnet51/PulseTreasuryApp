using PulseTreasury.Application.Accounts.Queries.GetAccountTransactions;
using PulseTreasury.Application.Tests.Fakes;
using PulseTreasury.Domain.Entities;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Tests.Accounts.Queries
{
    public sealed class GetAccountTransactionsQueryHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldReturnTransactionsOrderedByOccurredAtDescending()
        {
            var repo = new FakeTreasuryAccountRepository();
            var account = new TreasuryAccount(
                Guid.NewGuid(),
                "Operating EUR",
                "EUR",
                new Money(1000m, "EUR"),
                new Money(500m, "EUR"));

            var earlier = new DateTime(2026, 12, 10, 9, 0, 0, DateTimeKind.Utc);
            var later = new DateTime(2026, 12, 10, 14, 0, 0, DateTimeKind.Utc);

            account.Credit(new Money(200m, "EUR"), earlier, "Client A", "REF-1");
            account.Debit(new Money(100m, "EUR"), later, "Supplier B", "REF-2");
            await repo.AddAsync(account);

            var handler = new GetAccountTransactionsQueryHandler(repo);
            var result = await handler.HandleAsync(new GetAccountTransactionsQuery(account.Id));

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("REF-2", result[0].Reference);
            Assert.Equal("REF-1", result[1].Reference);
        }
    }
}
