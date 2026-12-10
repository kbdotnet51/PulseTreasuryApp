using PulseTreasury.Application.Abstractions;
using PulseTreasury.Application.Accounts.Abstractions;
using PulseTreasury.Application.Accounts.DTOs;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Commands.UpdateDailyLimit
{
    public sealed class UpdateDailyLimitCommandHandler
    {
        private readonly ITreasuryAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateDailyLimitCommandHandler(
            ITreasuryAccountRepository accountRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<TreasuryAccountDto> HandleAsync(
            UpdateDailyLimitCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var account = await _accountRepository.GetByIdAsync(command.AccountId, cancellationToken)
                ?? throw new KeyNotFoundException($"Compte de trésorerie introuvable : {command.AccountId}.");

            account.UpdateDailyTransferLimit(new Money(command.NewDailyLimit, command.Currency));

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new TreasuryAccountDto(
                account.Id,
                account.Name,
                account.Currency,
                account.Balance.Amount,
                account.DailyTransferLimit.Amount);
        }
    }
}
