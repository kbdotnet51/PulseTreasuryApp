using Microsoft.EntityFrameworkCore;

using PulseTreasury.Application.Accounts.Abstractions;
using PulseTreasury.Domain.Entities;
using PulseTreasury.Infrastructure.Persistence;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Infrastructure.Accounts.Repositories
{
    public sealed class TreasuryAccountRepository(PulseTreasuryDbContext dbContext)
    : ITreasuryAccountRepository
    {
        public Task<TreasuryAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => dbContext.TreasuryAccounts
                .Include(a => a.Transactions)
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        public async Task AddAsync(TreasuryAccount account, CancellationToken cancellationToken = default)
            => await dbContext.TreasuryAccounts.AddAsync(account, cancellationToken);
    }
}
