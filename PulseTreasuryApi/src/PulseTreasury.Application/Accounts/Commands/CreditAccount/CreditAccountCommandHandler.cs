using PulseTreasury.Application.Abstractions;
using PulseTreasury.Application.Accounts.Abstractions;
using PulseTreasury.Application.Accounts.DTOs;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Commands.CreditAccount
{
    public sealed class CreditAccountCommandHandler(
    ITreasuryAccountRepository accountRepository,
    IUnitOfWork unitOfWork)
    {
        public async Task<TreasuryTransactionDto> HandleAsync(
            CreditAccountCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var account = await accountRepository.GetByIdAsync(command.AccountId, cancellationToken)
                ?? throw new KeyNotFoundException($"Compte de trésorerie introuvable : {command.AccountId}.");
            var nowUtc = DateTime.UtcNow;
            var transaction = account.Credit(
                new Money(command.Amount, command.Currency),
                nowUtc,
                command.Counterparty,
                command.Reference,
                command.Note);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return new TreasuryTransactionDto(
                transaction.Id,
                transaction.OccurredAtUtc,
                transaction.Type.ToString(),
                transaction.Amount.Amount,
                transaction.Amount.Currency,
                transaction.Counterparty,
                transaction.Reference,
                transaction.Note);
        }
    }
}
