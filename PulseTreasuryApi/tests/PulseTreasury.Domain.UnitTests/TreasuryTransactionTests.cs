using PulseTreasury.Domain.Entities;
using PulseTreasury.Domain.Enums;
using PulseTreasury.Domain.Exceptions;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Domain.UnitTests
{
    public sealed class TreasuryTransactionTests
    {
        private static readonly DateTime SampleDateUtc = new(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc); //DateTime SampleDateUtc = new(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc);

        [Fact]
        public void Constructor_ShouldCreateTransactionAndNormalizeStrings_WhenArgumentsAreValid()
        {
            var id = Guid.NewGuid();
            var amount = new Money(500m, "EUR");

            var tx = new TreasuryTransaction(
                id,
                SampleDateUtc,
                TransactionType.Credit,
                amount,
                "  Acme Corp  ",
                "  INV-2026-001  ",
                "   ");

            Assert.Equal(id, tx.Id);
            Assert.Equal(SampleDateUtc, tx.OccurredAtUtc);
            Assert.Equal(TransactionType.Credit, tx.Type);
            Assert.Equal(amount, tx.Amount);
            Assert.Equal("Acme Corp", tx.Counterparty);
            Assert.Equal("INV-2026-001", tx.Reference);
            Assert.Null(tx.Note);
        }

        [Fact]
        public void Constructor_ShouldThrowDomainException_WhenIdIsEmpty()
        {
            var amount = new Money(100m, "EUR");

            Assert.Throws<DomainException>(() =>
                new TreasuryTransaction(
                    Guid.Empty,
                    SampleDateUtc,
                    TransactionType.Debit,
                    amount,
                    "Supplier",
                    "REF-1"));
        }

        [Fact]
        public void Constructor_ShouldThrowDomainException_WhenTransactionTypeIsInvalid()
        {
            var amount = new Money(100m, "EUR");
            var invalidType = (TransactionType)999;

            Assert.Throws<DomainException>(() =>
                new TreasuryTransaction(
                    Guid.NewGuid(),
                    SampleDateUtc,
                    invalidType,
                    amount,
                    "Supplier",
                    "REF-1"));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-25)]
        public void Constructor_ShouldThrowDomainException_WhenAmountIsNotPositive(decimal invalidAmount)
        {
            var money = new Money(invalidAmount, "EUR");

            Assert.Throws<DomainException>(() =>
                new TreasuryTransaction(
                    Guid.NewGuid(),
                    SampleDateUtc,
                    TransactionType.Credit,
                    money,
                    "Client",
                    "REF-2"));
        }

        [Theory]
        [InlineData("", "REF-1")]
        [InlineData("   ", "REF-1")]
        [InlineData(null, "REF-1")]
        [InlineData("Client", "")]
        [InlineData("Client", "   ")]
        [InlineData("Client", null)]
        public void Constructor_ShouldThrowDomainException_WhenCounterpartyOrReferenceIsMissing(
            string? counterparty,
            string? reference)
        {
            var amount = new Money(150m, "USD");

            Assert.Throws<DomainException>(() =>
                new TreasuryTransaction(
                    Guid.NewGuid(),
                    SampleDateUtc,
                    TransactionType.Debit,
                    amount,
                    counterparty!,
                    reference!));
        }

        [Fact]
        public void Constructor_ShouldThrowArgumentNullException_WhenAmountIsNull()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new TreasuryTransaction(
                    Guid.NewGuid(),
                    SampleDateUtc,
                    TransactionType.Credit,
                    null!,
                    "Client",
                    "REF-3"));
        }
    }
}
