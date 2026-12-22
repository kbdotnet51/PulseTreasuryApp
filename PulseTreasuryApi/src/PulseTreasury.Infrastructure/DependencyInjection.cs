using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using PulseTreasury.Application.Abstractions;
using PulseTreasury.Application.Accounts.Abstractions;
using PulseTreasury.Infrastructure.Accounts.Repositories;
using PulseTreasury.Infrastructure.Persistence;

using System;
using System.Collections.Generic;
using System.Text;

namespace PulseTreasury.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.AddDbContext<PulseTreasuryDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddScoped<ITreasuryAccountRepository, TreasuryAccountRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

            return services;
        }
    }
}
