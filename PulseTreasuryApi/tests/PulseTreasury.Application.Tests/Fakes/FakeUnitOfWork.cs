using PulseTreasury.Application.Abstractions;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Tests.Fakes
{
    internal sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveChangesCallCount { get; private set; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCallCount++;
            return Task.FromResult(1);
        }
    }
}
