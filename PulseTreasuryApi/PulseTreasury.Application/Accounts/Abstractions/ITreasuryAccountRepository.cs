using PulseTreasury.Domain.Entities;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Abstractions
{
    public interface ITreasuryAccountRepository
    {
        Task<TreasuryAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(TreasuryAccount account, CancellationToken cancellationToken = default);
    }
}
