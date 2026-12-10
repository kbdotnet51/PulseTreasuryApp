using PulseTreasury.Application.Abstractions;
using PulseTreasury.Application.Accounts.Abstractions;
using PulseTreasury.Application.Accounts.DTOs;
using PulseTreasury.Domain.Exceptions;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Commands.TransferBetweenAccounts
{
    public sealed class TransferBetweenAccountsCommandHandler
    {
        private readonly ITreasuryAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public TransferBetweenAccountsCommandHandler(
            ITreasuryAccountRepository accountRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<TreasuryTransactionDto> HandleAsync(
            TransferBetweenAccountsCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            if (command.SourceAccountId == command.DestinationAccountId)
            {
                throw new DomainException("Le compte source et le compte destination doivent être différents.");
            }

            var sourceAccount = await _accountRepository.GetByIdAsync(command.SourceAccountId, cancellationToken)
                ?? throw new KeyNotFoundException($"Compte source introuvable : {command.SourceAccountId}.");

            var destinationAccount = await _accountRepository.GetByIdAsync(command.DestinationAccountId, cancellationToken)
                ?? throw new KeyNotFoundException($"Compte destination introuvable : {command.DestinationAccountId}.");

            var amount = new Money(command.Amount, command.Currency);

            var debitTransaction = sourceAccount.Debit(
                amount,
                command.OccurredAtUtc,
                command.Counterparty,
                command.Reference,
                command.Note);

            destinationAccount.Credit(
                amount,
                command.OccurredAtUtc,
                command.Counterparty,
                command.Reference,
                command.Note);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new TreasuryTransactionDto(
                debitTransaction.Id,
                debitTransaction.OccurredAtUtc,
                debitTransaction.Type.ToString(),
                debitTransaction.Amount.Amount,
                debitTransaction.Amount.Currency,
                debitTransaction.Counterparty,
                debitTransaction.Reference,
                debitTransaction.Note);
        }
    }
}
