using FluentAssertions;

using Moq;

using PulseTreasury.Application.Abstractions;
using PulseTreasury.Application.Accounts.Abstractions;
using PulseTreasury.Application.Accounts.Commands.RenameAccount;
using PulseTreasury.Domain.Entities;
using PulseTreasury.Domain.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;

namespace PulseTreasury.Application.Tests.Accounts.Commands
{
    public sealed class RenameAccountCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_Should_Throw_KeyNotFoundException_When_Account_Does_Not_Exist()
        {
            // Arrange
            var repositoryMock = new Mock<ITreasuryAccountRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            var accountId = Guid.NewGuid();
            repositoryMock
                .Setup(r => r.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Domain.Entities.TreasuryAccount?)null);

            var handler = new RenameAccountCommandHandler(repositoryMock.Object, unitOfWorkMock.Object);
            var command = new RenameAccountCommand(accountId, "New Treasury Name");

            // Act
            var act = () => handler.HandleAsync(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<KeyNotFoundException>();
            unitOfWorkMock.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task HandleAsync_Should_Rename_Account_And_Save_Changes()
        {
            // Arrange
            var repositoryMock = new Mock<ITreasuryAccountRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            //var account = Domain.Entities.TreasuryAccount.Create("Main Treasury", "EUR", 1000m, 500m);
            var account = new TreasuryAccount(
           Guid.NewGuid(),
           "Main account EUR",
           "EUR",
           new Money(1000m, "EUR"),
           new Money(500m, "EUR"));
            repositoryMock
                .Setup(r => r.GetByIdAsync(account.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(account);

            unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var handler = new RenameAccountCommandHandler(repositoryMock.Object, unitOfWorkMock.Object);
            var command = new RenameAccountCommand(account.Id, "  New main account EUR  ");

            // Act
            var result = await handler.HandleAsync(command, CancellationToken.None);

            // Assert
            account.Name.Should().Be("New main account EUR");
            account.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<Domain.Events.AccountRenamedEvent>();
            result.Id.Should().Be(account.Id);
            result.Name.Should().Be("New main account EUR");

            unitOfWorkMock.Verify(
                u => u.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }


    }
}

