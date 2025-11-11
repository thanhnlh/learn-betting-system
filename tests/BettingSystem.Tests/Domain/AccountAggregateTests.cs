using System;
using Xunit;
using BettingSystem.Domain.Aggregates;

namespace BettingSystem.Tests.Domain
{
    public class AccountAggregateTests
    {
        [Fact]
        public void CreateNew_ShouldCreateAccountWithCorrectProperties()
        {
            // Arrange
            var accountId = Guid.NewGuid();
            var email = "test@example.com";
            var name = "Test User";
            var initialBalance = 1000m;

            // Act
            var account = Account.CreateNew(accountId, email, name, initialBalance);

            // Assert
            Assert.Equal(accountId, account.Id);
            Assert.Equal(email, account.Email);
            Assert.Equal(name, account.Name);
            Assert.Equal(initialBalance, account.Balance);
        }

        [Fact]
        public void Deposit_ShouldIncreaseBalance()
        {
            // Arrange
            var account = Account.CreateNew(Guid.NewGuid(), "test@example.com", "Test User", 1000m);

            // Act
            account.Deposit(500m);

            // Assert
            Assert.Equal(1500m, account.Balance);
        }

        [Fact]
        public void Deposit_WithNegativeAmount_ShouldThrowException()
        {
            // Arrange
            var account = Account.CreateNew(Guid.NewGuid(), "test@example.com", "Test User", 1000m);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => account.Deposit(-100m));
        }

        [Fact]
        public void Deposit_WithZeroAmount_ShouldThrowException()
        {
            // Arrange
            var account = Account.CreateNew(Guid.NewGuid(), "test@example.com", "Test User", 1000m);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => account.Deposit(0m));
        }

        [Fact]
        public void Withdraw_ShouldDecreaseBalance()
        {
            // Arrange
            var account = Account.CreateNew(Guid.NewGuid(), "test@example.com", "Test User", 1000m);

            // Act
            account.Withdraw(300m);

            // Assert
            Assert.Equal(700m, account.Balance);
        }

        [Fact]
        public void Withdraw_MoreThanBalance_ShouldThrowException()
        {
            // Arrange
            var account = Account.CreateNew(Guid.NewGuid(), "test@example.com", "Test User", 100m);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => account.Withdraw(200m));
        }

        [Fact]
        public void Withdraw_WithNegativeAmount_ShouldThrowException()
        {
            // Arrange
            var account = Account.CreateNew(Guid.NewGuid(), "test@example.com", "Test User", 1000m);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => account.Withdraw(-100m));
        }

        [Fact]
        public void MultipleOperations_ShouldMaintainCorrectBalance()
        {
            // Arrange
            var account = Account.CreateNew(Guid.NewGuid(), "test@example.com", "Test User", 1000m);

            // Act
            account.Deposit(500m);
            account.Withdraw(200m);
            account.Deposit(300m);
            account.Withdraw(600m);

            // Assert
            Assert.Equal(1000m, account.Balance);
        }

        [Fact]
        public void DepositAfterWithdrawal_ShouldWorkCorrectly()
        {
            // Arrange
            var account = Account.CreateNew(Guid.NewGuid(), "test@example.com", "Test User", 1000m);

            // Act
            account.Withdraw(200m);
            account.Deposit(300m);

            // Assert
            Assert.Equal(1100m, account.Balance);
        }

        [Fact]
        public void MultipleDeposits_ShouldAccumulate()
        {
            // Arrange
            var account = Account.CreateNew(Guid.NewGuid(), "test@example.com", "Test User", 500m);

            // Act
            account.Deposit(100m);
            account.Deposit(200m);
            account.Deposit(150m);

            // Assert
            Assert.Equal(950m, account.Balance);
        }
    }
}
