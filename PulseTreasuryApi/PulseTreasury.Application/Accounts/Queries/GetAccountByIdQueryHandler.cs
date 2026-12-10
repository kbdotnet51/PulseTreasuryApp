using PulseTreasury.Application.Accounts.Abstractions;
using PulseTreasury.Application.Accounts.DTOs;
using PulseTreasury.Application.Accounts.Queries.GetAccountById;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Queries
{
    public sealed class GetAccountByIdQueryHandler
    {
        private readonly ITreasuryAccountRepository _accountRepository;

        public GetAccountByIdQueryHandler(ITreasuryAccountRepository accountRepository)
        {
            _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        }

        public async Task<TreasuryAccountDto?> HandleAsync(
            GetAccountByIdQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var account = await _accountRepository.GetByIdAsync(query.AccountId, cancellationToken);
            if (account is null)
            {
                return null;
            }

            return new TreasuryAccountDto(
                account.Id,
                account.Name,
                account.Currency,
                account.Balance.Amount,
                account.DailyTransferLimit.Amount);
        }
    }
}
