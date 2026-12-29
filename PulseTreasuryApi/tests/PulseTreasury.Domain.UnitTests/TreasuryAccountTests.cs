using FluentAssertions;

using PulseTreasury.Domain.Entities;
using PulseTreasury.Domain.Enums;
using PulseTreasury.Domain.Events;
using PulseTreasury.Domain.Exceptions;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Domain.UnitTests
{
    public sealed class TreasuryAccountTests
    {
        private static readonly DateTime DayOneUtc = new(2026, 12, 6, 9, 30, 0, DateTimeKind.Utc);
        private static readonly DateTime DayTwoUtc = new(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc);

        private static TreasuryAccount CreateValidAccount(
            decimal initialBalance = 1000m,
            decimal dailyLimit = 500m,
            string currency = "EUR")
        {
            return new TreasuryAccount(
                Guid.NewGuid(),
                "  Operating Account  ",
                currency.ToLowerInvariant(),
                new Money(initialBalance, currency),
                new Money(dailyLimit, currency));
        }

        [Fact]
        public void Constructor_ShouldInitializeAccountAndNormalizeValues_WhenArgumentsAreValid()
        {
            var id = Guid.NewGuid();
            var account = new TreasuryAccount(
                id,
                "  Main Treasury  ",
                "eur",
                new Money(2500m, "EUR"),
                new Money(1000m, "EUR"));

            Assert.Equal(id, account.Id);
            Assert.Equal("Main Treasury", account.Name);
            Assert.Equal("EUR", account.Currency);
            Assert.Equal(new Money(2500m, "EUR"), account.Balance);
            Assert.Equal(new Money(1000m, "EUR"), account.DailyTransferLimit);
            Assert.Empty(account.Transactions);
        }

        [Fact]
        public void Constructor_ShouldThrowDomainException_WhenCurrencyMismatchOrInvalidLimits()
        {
            var id = Guid.NewGuid();

            Assert.Throws<DomainException>(() =>
                new TreasuryAccount(id, "Acc", "EUR", new Money(100m, "USD"), new Money(50m, "EUR")));

            Assert.Throws<DomainException>(() =>
                new TreasuryAccount(id, "Acc", "EUR", new Money(100m, "EUR"), new Money(50m, "USD")));

            Assert.Throws<DomainException>(() =>
                new TreasuryAccount(id, "Acc", "EUR", new Money(-1m, "EUR"), new Money(50m, "EUR")));

            Assert.Throws<DomainException>(() =>
                new TreasuryAccount(id, "Acc", "EUR", new Money(100m, "EUR"), new Money(0m, "EUR")));
        }

        [Fact]
        public void Credit_ShouldIncreaseBalanceAndRecordCreditTransaction()
        {
            var account = CreateValidAccount(initialBalance: 1000m, dailyLimit: 500m, currency: "EUR");

            var tx = account.Credit(
                new Money(300m, "EUR"),
                DayOneUtc,
                "Client A",
                "PAY-100",
                "Settlement");

            Assert.Equal(new Money(1300m, "EUR"), account.Balance);
            Assert.Single(account.Transactions);
            Assert.Equal(TransactionType.Credit, tx.Type);
            Assert.Equal(new Money(300m, "EUR"), tx.Amount);
            Assert.Equal("Settlement", tx.Note);
        }

        [Fact]
        public void Debit_ShouldDecreaseBalanceAndRecordDebitTransaction_WhenWithinBalanceAndDailyLimit()
        {
            var account = CreateValidAccount(initialBalance: 1000m, dailyLimit: 600m, currency: "EUR");

            var tx = account.Debit(
                new Money(250m, "EUR"),
                DayOneUtc,
                "Vendor B",
                "BILL-201");

            Assert.Equal(new Money(750m, "EUR"), account.Balance);
            Assert.Single(account.Transactions);
            Assert.Equal(TransactionType.Debit, tx.Type);
            Assert.Equal(new Money(250m, "EUR"), account.GetDebitedTotalForDate(DayOneUtc));
        }

        [Fact]
        public void Debit_ShouldThrowDomainException_WhenBalanceIsInsufficient()
        {
            var account = CreateValidAccount(initialBalance: 200m, dailyLimit: 1000m, currency: "EUR");

            var ex = Assert.Throws<DomainException>(() =>
                account.Debit(new Money(250m, "EUR"), DayOneUtc, "Vendor B", "BILL-202"));

            Assert.Contains("Solde insuffisant", ex.Message);
            Assert.Equal(new Money(200m, "EUR"), account.Balance);
            Assert.Empty(account.Transactions);
        }

        [Fact]
        public void Debit_ShouldThrowDomainException_WhenDailyLimitIsExceededOnSameUtcDay()
        {
            var account = CreateValidAccount(initialBalance: 2000m, dailyLimit: 500m, currency: "EUR");
            account.Debit(new Money(350m, "EUR"), DayOneUtc, "Vendor 1", "BILL-1");

            var ex = Assert.Throws<DomainException>(() =>
                account.Debit(new Money(200m, "EUR"), DayOneUtc.AddHours(3), "Vendor 2", "BILL-2"));

            Assert.Contains("plafond journalier", ex.Message, StringComparison.OrdinalIgnoreCase);
            Assert.Equal(new Money(1650m, "EUR"), account.Balance);
            Assert.Single(account.Transactions);
        }

        [Fact]
        public void Debit_ShouldAllowAdditionalDebit_OnAnotherUtcDay()
        {
            var account = CreateValidAccount(initialBalance: 2000m, dailyLimit: 500m, currency: "EUR");
            account.Debit(new Money(500m, "EUR"), DayOneUtc, "Vendor 1", "BILL-1");

            var secondTx = account.Debit(new Money(400m, "EUR"), DayTwoUtc, "Vendor 2", "BILL-2");

            Assert.Equal(new Money(1100m, "EUR"), account.Balance);
            Assert.Equal(2, account.Transactions.Count);
            Assert.Equal(TransactionType.Debit, secondTx.Type);
            Assert.Equal(new Money(500m, "EUR"), account.GetDebitedTotalForDate(DayOneUtc));
            Assert.Equal(new Money(400m, "EUR"), account.GetDebitedTotalForDate(DayTwoUtc));
        }

        [Fact]
        public void UpdateDailyTransferLimit_ShouldUpdateLimit_WhenValidAndSameCurrency()
        {
            var account = CreateValidAccount(initialBalance: 1000m, dailyLimit: 500m, currency: "EUR");

            account.UpdateDailyTransferLimit(new Money(1200m, "EUR"));

            Assert.Equal(new Money(1200m, "EUR"), account.DailyTransferLimit);
        }

        [Fact]
        public void UpdateDailyTransferLimit_ShouldThrowDomainException_WhenInvalidOrDifferentCurrency()
        {
            var account = CreateValidAccount(initialBalance: 1000m, dailyLimit: 500m, currency: "EUR");

            Assert.Throws<DomainException>(() => account.UpdateDailyTransferLimit(new Money(800m, "USD")));
            Assert.Throws<DomainException>(() => account.UpdateDailyTransferLimit(new Money(0m, "EUR")));
            Assert.Throws<DomainException>(() => account.UpdateDailyTransferLimit(new Money(-100m, "EUR")));
        }

        [Fact]
        public void ShouldRenameAccount_And_AddAccountEvent()
        {
            //Arrange
            var account = CreateValidAccount(initialBalance: 1111m, dailyLimit: 555m, currency: "MAD");
            var occuredAtUtc = DateTime.UtcNow;

            //Act
            account.Rename(" New Account Name ", occuredAtUtc);

            //Assert
            account.Name.Should().Be("New Account Name");

            var renamedEvent = account.DomainEvents
             .Should().ContainSingle()
             .Which.Should().BeOfType<AccountRenamedEvent>()
             .Subject;
            renamedEvent.Should().BeOfType<AccountRenamedEvent>();
            renamedEvent.AccoundId.Should().Be(account.Id);
            renamedEvent.OldName.Should().Be("Operating Account");
            renamedEvent.NewName.Should().Be("New Account Name");
            renamedEvent.OccuredAtUtc.Should().Be(occuredAtUtc);

            account.ClearDomainEvent();
            account.DomainEvents.Should().BeEmpty();
        }

        [Fact]
        public void Rename_Should_Not_Add_Event_When_Name_Is_Unchanged()
        {
            // Arrange
            var account = CreateValidAccount(initialBalance: 1111m, dailyLimit: 555m, currency: "MAD");
            var occurredAt = new DateTime(2026, 12, 25, 11, 25, 0, DateTimeKind.Utc);

            // Act
            account.Rename("  Operating Account  ", occurredAt);

            // Assert
            account.Name.Should().Be("Operating Account");
            account.DomainEvents.Should().BeEmpty();
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Rename_Should_Throw_DomainException_And_Not_Add_Event_When_Name_Is_Invalid(string invalidName)
        {
            // Arrange
            var account = CreateValidAccount(initialBalance: 2222m, dailyLimit: 333m, currency: "SFR");
            var occurredAt = new DateTime(2026, 12, 27, 14, 0, 0, DateTimeKind.Utc);

            // Act
            var act = () => account.Rename(invalidName, occurredAt);

            // Assert
            act.Should().Throw<DomainException>();
            account.Name.Should().Be("Operating Account");
            account.DomainEvents.Should().BeEmpty();
        }
    }
}
