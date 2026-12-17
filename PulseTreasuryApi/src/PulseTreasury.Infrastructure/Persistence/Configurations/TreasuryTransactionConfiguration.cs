using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using PulseTreasury.Domain.Entities;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Infrastructure.Persistence.Configurations
{
    internal sealed class TreasuryTransactionConfiguration : IEntityTypeConfiguration<TreasuryTransaction>
    {
        public void Configure(EntityTypeBuilder<TreasuryTransaction> builder)
        {
            builder.ToTable("TreasuryTransactions");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id)
             .ValueGeneratedNever();

            builder.Property(t => t.OccurredAtUtc)
                .IsRequired();

            builder.Property(t => t.Type)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.OwnsOne(t => t.Amount, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("Amount")
                    .HasPrecision(18, 2)
                    .IsRequired();

                money.Property(m => m.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(3)
                    .IsRequired();
            });

            builder.Property(t => t.Counterparty)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(t => t.Reference)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.Note)
                .HasMaxLength(500);
        }
    }
}
