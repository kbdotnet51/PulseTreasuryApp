using PulseTreasury.Domain.Abstractions;
using PulseTreasury.Domain.Enums;
using PulseTreasury.Domain.Events;
using PulseTreasury.Domain.Exceptions;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace PulseTreasury.Domain.Entities
{
    public sealed class TreasuryAccount
    {
        private readonly List<TreasuryTransaction> _transactions = [];
        private readonly List<IDomainEvent> _domainEvents = [];

        public Guid Id { get; }
        public string Name { get; private set; }
        public string Currency { get; }
        public Money Balance { get; private set; }
        public Money DailyTransferLimit { get; private set; }
        public IReadOnlyCollection<TreasuryTransaction> Transactions => _transactions.AsReadOnly();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        private TreasuryAccount() { }

        public TreasuryAccount(
            Guid id,
            string name,
            string currency,
            Money initialBalance,
            Money dailyTransferLimit)
        {
            ArgumentNullException.ThrowIfNull(initialBalance);
            ArgumentNullException.ThrowIfNull(dailyTransferLimit);

            if (id == Guid.Empty)
            {
                throw new DomainException("L'identifiant du compte ne peut pas être vide.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new DomainException("Le nom du compte est obligatoire.");
            }

            if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length != 3)
            {
                throw new DomainException("La devise du compte doit être un code ISO sur 3 lettres.");
            }

            var normalizedCurrency = currency.Trim().ToUpperInvariant();

            if (!initialBalance.HasCurrency(normalizedCurrency))
            {
                throw new DomainException("La devise du solde initial doit correspondre à la devise du compte.");
            }

            if (initialBalance.IsNegative())
            {
                throw new DomainException("Le solde initial ne peut pas être négatif.");
            }

            if (!dailyTransferLimit.HasCurrency(normalizedCurrency))
            {
                throw new DomainException("La devise du plafond journalier doit correspondre à la devise du compte.");
            }

            if (!dailyTransferLimit.IsPositive())
            {
                throw new DomainException("Le plafond journalier doit être strictement positif.");
            }

            Id = id;
            Name = name.Trim();
            Currency = normalizedCurrency;
            Balance = initialBalance;
            DailyTransferLimit = dailyTransferLimit;
        }

        public void Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
            {
                throw new DomainException("Le nouveau nom est obligatoire.");
            }

            Name = newName.Trim();
        }

        public void UpdateDailyTransferLimit(Money newLimit)
        {
            ArgumentNullException.ThrowIfNull(newLimit);

            if (!Balance.IsSameCurrency(newLimit))
            {
                throw new DomainException("La devise du nouveau plafond doit correspondre à la devise du compte.");
            }

            if (!newLimit.IsPositive())
            {
                throw new DomainException("Le nouveau plafond journalier doit être strictement positif.");
            }

            DailyTransferLimit = newLimit;
        }

        public TreasuryTransaction Credit(
            Money amount,
            DateTime occurredAtUtc,
            string counterparty,
            string reference,
            string? note = null)
        {
            ValidateMovementAmount(amount);

            var transaction = new TreasuryTransaction(
                Guid.NewGuid(),
                occurredAtUtc,
                TransactionType.Credit,
                amount,
                counterparty,
                reference,
                note);

            Balance = Balance.Add(amount);
            _transactions.Add(transaction);

            return transaction;
        }

        public TreasuryTransaction Debit(
            Money amount,
            DateTime occurredAtUtc,
            string counterparty,
            string reference,
            string? note = null)
        {
            ValidateMovementAmount(amount);

            if (Balance.IsLessThan(amount))
            {
                throw new DomainException("Solde insuffisant pour exécuter ce débit.");
            }

            var alreadyDebitedToday = GetDebitedTotalForDate(occurredAtUtc.Date);
            var projectedDailyDebit = alreadyDebitedToday.Add(amount);

            if (projectedDailyDebit.IsGreaterThan(DailyTransferLimit))
            {
                throw new DomainException("Le plafond journalier de débit est dépassé.");
            }

            var transaction = new TreasuryTransaction(
                Guid.NewGuid(),
                occurredAtUtc,
                TransactionType.Debit,
                amount,
                counterparty,
                reference,
                note);

            Balance = Balance.Subtract(amount);
            _transactions.Add(transaction);

            return transaction;
        }

        public Money GetDebitedTotalForDate(DateTime utcDate)
        {
            return _transactions
                .Where(t => t.Type == TransactionType.Debit && t.OccurredAtUtc.Date == utcDate.Date)
                .Aggregate(Money.Zero(Currency), (total, tx) => total.Add(tx.Amount));
        }

        private void ValidateMovementAmount(Money amount)
        {
            ArgumentNullException.ThrowIfNull(amount);

            if (!Balance.IsSameCurrency(amount))
            {
                throw new DomainException("La devise du mouvement doit correspondre à la devise du compte.");
            }

            if (!amount.IsPositive())
            {
                throw new DomainException("Le montant du mouvement doit être strictement positif.");
            }
        }

        void AddDomainEvent(IDomainEvent domainEvent)
        {
            ArgumentNullException.ThrowIfNull(domainEvent);
            _domainEvents.Add(domainEvent);
        }
        public void ClearDomainEvent() => _domainEvents.Clear();

        public void Rename(string newName, DateTime OccuredAtUtc)
        {
            if (string.IsNullOrWhiteSpace(newName))
            {
                throw new DomainException("Le nom du compte ne peut pas être vide.");
            }
            var normalizedNewName = newName.Trim();

            if (string.Equals(Name, normalizedNewName, StringComparison.Ordinal))
            {
                return;
            }
            var oldName = Name;
            Name = normalizedNewName;

            AddDomainEvent(new AccountRenamedEvent(Id, oldName, normalizedNewName, OccuredAtUtc));
        }
    }
}
