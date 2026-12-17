using PulseTreasury.Domain.Enums;
using PulseTreasury.Domain.Exceptions;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Domain.Entities
{
    public sealed class TreasuryTransaction
    {
        public Guid Id { get; }
        public DateTime OccurredAtUtc { get; }
        public TransactionType Type { get; }
        public Money Amount { get; }
        public string Counterparty { get; }
        public string Reference { get; }
        public string? Note { get; }

        private TreasuryTransaction() { }

        public TreasuryTransaction(
            Guid id,
            DateTime occurredAtUtc,
            TransactionType type,
            Money amount,
            string counterparty,
            string reference,
            string? note = null)
        {
            ArgumentNullException.ThrowIfNull(amount);

            if (id == Guid.Empty)
            {
                throw new DomainException("L'identifiant de la transaction ne peut pas être vide.");
            }

            if (occurredAtUtc == default)
                throw new ArgumentException("La date de transaction ne peut pas être vide.", nameof(occurredAtUtc));

            OccurredAtUtc = occurredAtUtc.ToUniversalTime();

            if (!Enum.IsDefined(type))
            {
                throw new DomainException("Le type de transaction est invalide.");
            }

            if (amount.Amount <= 0m)
            {
                throw new DomainException("Le montant d'une transaction doit être strictement positif.");
            }

            if (string.IsNullOrWhiteSpace(counterparty))
            {
                throw new DomainException("La contrepartie de la transaction est obligatoire.");
            }

            if (string.IsNullOrWhiteSpace(reference))
            {
                throw new DomainException("La référence de la transaction est obligatoire.");
            }

            Id = id;
            OccurredAtUtc = occurredAtUtc;
            Type = type;
            Amount = amount;
            Counterparty = counterparty.Trim();
            Reference = reference.Trim();
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        }
    }
}
