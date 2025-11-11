using System;
using BettingSystem.Domain.Events;
using BettingSystem.Domain.Aggregates;

namespace BettingSystem.Domain.Aggregates
{
    /// <summary>
    /// Account aggregate root using Event Sourcing.
    /// The Account state is reconstructed from its event history.
    /// </summary>
    public class Account : AggregateRoot
    {
        public string Email { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public decimal Balance { get; private set; }

        // Internal constructor for hydration from events
        internal Account() { }

        // Factory method to create a new account
        public static Account CreateNew(Guid accountId, string email, string name, decimal initialBalance)
        {
            var account = new Account { Id = accountId };
            account.RaiseEvent(new AccountCreatedEvent(accountId, email, name, initialBalance));
            return account;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new InvalidOperationException("Deposit amount must be positive");

            RaiseEvent(new FundsDepositedEvent(Id, amount));
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new InvalidOperationException("Withdrawal amount must be positive");

            if (Balance < amount)
                throw new InvalidOperationException("Insufficient funds");

            RaiseEvent(new FundsWithdrawnEvent(Id, amount));
        }

        // Event handling - reconstructs state from events
        protected override void ApplyEvent(DomainEvent domainEvent)
        {
            switch (domainEvent)
            {
                case AccountCreatedEvent e:
                    Id = e.AccountId;
                    Email = e.Email;
                    Name = e.Name;
                    Balance = e.InitialBalance;
                    break;

                case FundsDepositedEvent e:
                    Balance += e.Amount;
                    break;

                case FundsWithdrawnEvent e:
                    Balance -= e.Amount;
                    break;
            }
        }
    }
}
