using PulseTreasury.Application.Accounts.Abstractions;
using PulseTreasury.Application.Accounts.DTOs;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application.Accounts.Queries.GetAccountTransactions
{
    public sealed class GetAccountTransactionsQueryHandler
    {
        private readonly ITreasuryAccountRepository _accountRepository;

        public GetAccountTransactionsQueryHandler(ITreasuryAccountRepository accountRepository)
        {
            _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        }

        public async Task<IReadOnlyList<TreasuryTransactionDto>?> HandleAsync(
            GetAccountTransactionsQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var account = await _accountRepository.GetByIdAsync(query.AccountId, cancellationToken);
            if (account is null)
            {
                return null;
            }

            return account.Transactions
                .OrderByDescending(t => t.OccurredAtUtc)
                .Select(t => new TreasuryTransactionDto(
                    t.Id,
                    t.OccurredAtUtc,
                    t.Type.ToString(),
                    t.Amount.Amount,
                    t.Amount.Currency,
                    t.Counterparty,
                    t.Reference,
                    t.Note))
                .ToList();
        }
    }
}
