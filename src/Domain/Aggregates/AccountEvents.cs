using System;
using BettingSystem.Domain.Events;

namespace BettingSystem.Domain.Aggregates
{
    /// <summary>
    /// Events for the Account aggregate.
    /// </summary>

    public class AccountCreatedEvent : DomainEvent
    {
        public Guid AccountId { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public decimal InitialBalance { get; set; }

        public AccountCreatedEvent(Guid accountId, string email, string name, decimal initialBalance)
        {
            AccountId = accountId;
            Email = email;
            Name = name;
            InitialBalance = initialBalance;
        }
    }

    public class FundsDepositedEvent : DomainEvent
    {
        public Guid AccountId { get; set; }
        public decimal Amount { get; set; }

        public FundsDepositedEvent(Guid accountId, decimal amount)
        {
            AccountId = accountId;
            Amount = amount;
        }
    }

    public class FundsWithdrawnEvent : DomainEvent
    {
        public Guid AccountId { get; set; }
        public decimal Amount { get; set; }

        public FundsWithdrawnEvent(Guid accountId, decimal amount)
        {
            AccountId = accountId;
            Amount = amount;
        }
    }
}
