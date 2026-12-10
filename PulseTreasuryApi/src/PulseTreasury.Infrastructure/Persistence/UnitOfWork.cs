using PulseTreasury.Application.Abstractions;

using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace PulseTreasury.Infrastructure.Persistence
{
    public sealed class UnitOfWork(PulseTreasuryDbContext context) : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return context.SaveChangesAsync(cancellationToken);
        }
    }
}
