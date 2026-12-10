using PulseTreasury.Application.Abstractions;
using PulseTreasury.Application.Accounts.Abstractions;
using PulseTreasury.Application.Accounts.DTOs;
using PulseTreasury.Domain.Entities;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Commands.CreateAccount
{
    public sealed class CreateAccountCommandHandler(
    ITreasuryAccountRepository accountRepository,
    IUnitOfWork unitOfWork)
    {
        public async Task<TreasuryAccountDto> HandleAsync(
            CreateAccountCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var account = new TreasuryAccount(
                Guid.NewGuid(),
                command.Name,
                command.Currency,
                new Money(command.InitialBalance, command.Currency),
                new Money(command.DailyTransferLimit, command.Currency));

            await accountRepository.AddAsync(account, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return new TreasuryAccountDto(
                account.Id,
                account.Name,
                account.Currency,
                account.Balance.Amount,
                account.DailyTransferLimit.Amount);
        }
    }
}
