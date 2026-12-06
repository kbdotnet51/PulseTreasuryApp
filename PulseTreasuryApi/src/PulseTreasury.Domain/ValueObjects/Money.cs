using PulseTreasury.Domain.Exceptions;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Domain.ValueObjects
{
    public sealed record Money
    {
        public decimal Amount { get; }
        public string Currency { get; }

        public Money(decimal amount, string currency)
        {
            if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length != 3)
            {
                throw new DomainException("La devise doit être un code ISO sur 3 lettres (ex. EUR, USD, MAD).");
            }

            Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
            Currency = currency.Trim().ToUpperInvariant();
        }

        public static Money Zero(string currency) => new(0m, currency);

        public bool IsZero() => Amount == 0m;
        public bool IsPositive() => Amount > 0m;
        public bool IsNegative() => Amount < 0m;

        public bool IsSameCurrency(Money other)
        {
            ArgumentNullException.ThrowIfNull(other);
            return Currency == other.Currency;
        }

        public bool HasCurrency(string currency) =>
            !string.IsNullOrWhiteSpace(currency) &&
            Currency == currency.Trim().ToUpperInvariant();

        public Money Add(Money other)
        {
            EnsureSameCurrency(other);
            return new Money(Amount + other.Amount, Currency);
        }

        public Money Subtract(Money other)
        {
            EnsureSameCurrency(other);
            return new Money(Amount - other.Amount, Currency);
        }

        public bool IsGreaterThan(Money other)
        {
            EnsureSameCurrency(other);
            return Amount > other.Amount;
        }

        public bool IsGreaterThanOrEqual(Money other)
        {
            EnsureSameCurrency(other);
            return Amount >= other.Amount;
        }

        public bool IsLessThan(Money other)
        {
            EnsureSameCurrency(other);
            return Amount < other.Amount;
        }

        private void EnsureSameCurrency(Money other)
        {
            ArgumentNullException.ThrowIfNull(other);

            if (!IsSameCurrency(other))
            {
                throw new DomainException(
                    $"Incompatibilité de devises : impossible d'opérer {Currency} avec {other.Currency}.");
            }
        }
    }
}
