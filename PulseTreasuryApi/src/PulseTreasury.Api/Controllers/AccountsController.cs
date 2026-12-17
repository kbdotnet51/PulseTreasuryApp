using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore.Update.Internal;

using PulseTreasury.Api.Contracts.Accounts;
using PulseTreasury.Application.Accounts.Commands.CreateAccount;
using PulseTreasury.Application.Accounts.Commands.CreditAccount;
using PulseTreasury.Application.Accounts.Commands.DebitAccount;
using PulseTreasury.Application.Accounts.Commands.RenameAccount;
using PulseTreasury.Application.Accounts.Commands.TransferBetweenAccounts;
using PulseTreasury.Application.Accounts.Commands.UpdateDailyLimit;
using PulseTreasury.Application.Accounts.DTOs;
using PulseTreasury.Application.Accounts.Queries.GetAccountById;
using PulseTreasury.Application.Accounts.Queries.GetAccountTransactions;

using System.Security.Principal;

namespace PulseTreasury.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(TreasuryAccountDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(
            [FromBody] CreateAccountRequest request,
            [FromServices] CreateAccountCommandHandler handler,
            CancellationToken cancellationToken)
        {
            var command = new CreateAccountCommand
            (request.Name,
             request.Currency,
             request.InitialBalance,
             request.DailyTransferLimit);

            var result = await handler.HandleAsync(command, cancellationToken);


            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result); ;
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(TreasuryAccountDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetById(
            Guid id,
            [FromServices] GetAccountByIdQueryHandler handler,
            CancellationToken cancellationToken)
        {
            var query = new GetAccountByIdQuery(id);
            var account = await handler.HandleAsync(query, cancellationToken);

            return account is null ? NotFound() : Ok(account);
        }

        [HttpGet("{id:guid}/transactions")]
        [ProducesResponseType(typeof(TreasuryTransactionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetTransactions(
            Guid id,
            [FromServices] GetAccountTransactionsQueryHandler handler,
            CancellationToken cancellationToken)
        {
            var query = new GetAccountTransactionsQuery(id);
            var transactions = await handler.HandleAsync(query, cancellationToken);

            return transactions is null ? NotFound() : Ok(transactions);
        }

        [HttpPost("{id:guid}/credit")]
        [ProducesResponseType(typeof(TreasuryTransactionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Credit(
            Guid id,
            [FromBody] AccountOperationRequest request,
            [FromServices] CreditAccountCommandHandler handler,
            CancellationToken cancellationToken
            )
        {
            var command = new CreditAccountCommand(
                id,
                request.Amount,
                request.Currency,
                request.OccurredAtUtc,
                request.Counterparty,
                request.Reference,
                request.Note);

            var result = await handler.HandleAsync(command, cancellationToken);

            return Ok(result);
        }

        [HttpPost("{id:guid}/debit")]
        [ProducesResponseType(typeof(TreasuryTransactionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Debit(
            Guid id,
            [FromBody] AccountOperationRequest request,
            [FromServices] DebitAccountCommandHandler handler,
            CancellationToken cancellationToken)
        {
            var command = new DebitAccountCommand(
                id,
                request.Amount,
                request.Currency,
                request.OccurredAtUtc,
                request.Counterparty,
                request.Reference,
                request.Note);

            var result = await handler.HandleAsync(command, cancellationToken);

            return Ok(result);
        }

        [HttpPost("id:guid")]
        [ProducesResponseType(typeof(TreasuryTransactionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Transfer(
            Guid id,
            [FromBody] TransferRequest request,
            [FromServices] TransferBetweenAccountsCommandHandler handler,
            CancellationToken cancellationToken)
        {
            var commad = new TransferBetweenAccountsCommand(
                id,
                request.DestinationAccountId,
                request.Amount,
                request.Currency,
                request.OccurredAtUtc,
                request.Counterparty,
                request.Reference,
                request.Note);
            var result = await handler.HandleAsync(commad, cancellationToken);

            return Ok(result);
        }

        [HttpPut("{id:guid}/daily-limit")]
        [ProducesResponseType(typeof(TreasuryAccountDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateDailyLimit(
        Guid id,
        [FromBody] UpdateDailyLimitRequest request,
        [FromServices] UpdateDailyLimitCommandHandler handler,
        CancellationToken cancellationToken)
        {
            var command = new UpdateDailyLimitCommand(
                id,
                request.DailyTransferLimit,
                request.Currency);

            var result = await handler.HandleAsync(command, cancellationToken);

            return Ok(result);
        }

        [HttpPatch("{id:guid}/rename")]
        [ProducesResponseType(typeof(TreasuryAccountDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Rename(
           Guid id,
           [FromBody] RenameAccountRequest request,
           [FromServices] RenameAccountCommandHandler handler,
           CancellationToken cancellationToken)
        {
            var command = new RenameAccountCommand(id, request.NewName);
            var result = await handler.HandleAsync(command, cancellationToken);

            return Ok(result);
        }
    }
}
