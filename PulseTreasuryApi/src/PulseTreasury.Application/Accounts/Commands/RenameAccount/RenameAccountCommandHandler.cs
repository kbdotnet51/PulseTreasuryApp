using PulseTreasury.Application.Abstractions;
using PulseTreasury.Application.Accounts.Abstractions;
using PulseTreasury.Application.Accounts.DTOs;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Commands.RenameAccount
{
    public sealed class RenameAccountCommandHandler
    {
        private readonly ITreasuryAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RenameAccountCommandHandler(
            ITreasuryAccountRepository accountRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<TreasuryAccountDto> HandleAsync(
            RenameAccountCommand command,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(command);

            var account = await _accountRepository.GetByIdAsync(command.id, cancellationToken)
                ?? throw new KeyNotFoundException($"Compte de trésorerie introuvable : {command.id}.");
            var utcNow = DateTime.UtcNow;
            account.Rename(command.newName, utcNow);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new TreasuryAccountDto(

                account.Id,
                account.Name,
                account.Currency,
                account.Balance.Amount,
                account.DailyTransferLimit.Amount
            );
        }
    }
}
