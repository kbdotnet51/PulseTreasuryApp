using PulseTreasury.Application.Abstractions;
using PulseTreasury.Application.Accounts.Abstractions;
using PulseTreasury.Application.Accounts.DTOs;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Commands.DebitAccount
{
    public sealed class DebitAccountCommandHandler
    {
        private readonly ITreasuryAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DebitAccountCommandHandler(
            ITreasuryAccountRepository accountRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<TreasuryTransactionDto> HandleAsync(
            DebitAccountCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var account = await _accountRepository.GetByIdAsync(command.AccountId, cancellationToken)
                ?? throw new KeyNotFoundException($"Compte de trésorerie introuvable : {command.AccountId}.");

            var transaction = account.Debit(
                new Money(command.Amount, command.Currency),
                command.OccurredAtUtc,
                command.Counterparty,
                command.Reference,
                command.Note);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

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
