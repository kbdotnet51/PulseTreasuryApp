using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using PulseTreasury.Domain.Entities;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Infrastructure.Persistence.Configurations
{
    internal sealed class TreasuryAccountConfiguration : IEntityTypeConfiguration<TreasuryAccount>
    {
        public void Configure(EntityTypeBuilder<TreasuryAccount> builder)
        {
            builder.ToTable("TreasuryAccounts");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(a => a.Currency)
                .IsRequired()
                .HasMaxLength(3);

            builder.OwnsOne(a => a.Balance, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("BalanceAmount")
                    .HasPrecision(18, 2)
                    .IsRequired();

                money.Property(m => m.Currency)
                    .HasColumnName("BalanceCurrency")
                    .HasMaxLength(3)
                    .IsRequired();
            });

            builder.OwnsOne(a => a.DailyTransferLimit, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("DailyTransferLimitAmount")
                    .HasPrecision(18, 2)
                    .IsRequired();

                money.Property(m => m.Currency)
                    .HasColumnName("DailyTransferLimitCurrency")
                    .HasMaxLength(3)
                    .IsRequired();
            });

            builder.HasMany(a => a.Transactions)
                .WithOne()
                .HasForeignKey("TreasuryAccountId")
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(a => a.Transactions)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Ignore(a => a.DomainEvents);
        }
    }
}
