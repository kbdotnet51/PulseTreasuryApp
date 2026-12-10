using PulseTreasury.Application.Abstractions;
using PulseTreasury.Application.Accounts.Abstractions;
using PulseTreasury.Domain.Entities;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Tests.Fakes
{
    internal sealed class FakeTreasuryAccountRepository : ITreasuryAccountRepository
    {
        private readonly Dictionary<Guid, TreasuryAccount> _accounts = [];
        public IReadOnlyDictionary<Guid, TreasuryAccount> Accounts => _accounts;

        public Task<TreasuryAccount?> GetByIdAsync(Guid Id, CancellationToken cancellationToken = default)
        {
            _accounts.TryGetValue(Id, out var account);
            return Task.FromResult(account);

        }

        public Task AddAsync(TreasuryAccount acount, CancellationToken cancellationToken = default)
        {
            _accounts[acount.Id] = acount;
            return Task.CompletedTask;
        }
    }

 
}
