using Microsoft.EntityFrameworkCore;

using PulseTreasury.Domain.Entities;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Infrastructure.Persistence
{
    public sealed class PulseTreasuryDbContext(DbContextOptions<PulseTreasuryDbContext> options)
    : DbContext(options)
    {
        public DbSet<TreasuryAccount> TreasuryAccounts => Set<TreasuryAccount>();
        public DbSet<TreasuryTransaction> TreasuryTransactions => Set<TreasuryTransaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PulseTreasuryDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
