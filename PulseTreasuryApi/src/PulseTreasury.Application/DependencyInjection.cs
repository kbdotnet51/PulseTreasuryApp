using Microsoft.Extensions.DependencyInjection;

using PulseTreasury.Application.Accounts.Commands.CreateAccount;
using PulseTreasury.Application.Accounts.Commands.CreditAccount;
using PulseTreasury.Application.Accounts.Commands.DebitAccount;
using PulseTreasury.Application.Accounts.Commands.RenameAccount;
using PulseTreasury.Application.Accounts.Commands.TransferBetweenAccounts;
using PulseTreasury.Application.Accounts.Commands.UpdateDailyLimit;
using PulseTreasury.Application.Accounts.Queries.GetAccountById;
using PulseTreasury.Application.Accounts.Queries.GetAccountTransactions;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<CreateAccountCommandHandler>();
            services.AddScoped<CreditAccountCommandHandler>();
            services.AddScoped<DebitAccountCommandHandler>();
            services.AddScoped<UpdateDailyLimitCommandHandler>();
            services.AddScoped<TransferBetweenAccountsCommandHandler>();
            services.AddScoped<RenameAccountCommandHandler>();

            services.AddScoped<GetAccountByIdQueryHandler>();
            services.AddScoped<GetAccountTransactionsQueryHandler>();

            return services;
        }
    }
}
