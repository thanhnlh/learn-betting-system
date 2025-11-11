using System;
using BettingSystem.Application.CQRS;

namespace BettingSystem.Application.Commands
{
    /// <summary>
    /// Commands for Account management.
    /// </summary>

    public class CreateAccountCommand : ICommand
    {
        public Guid AccountId { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public decimal InitialBalance { get; set; }

        public CreateAccountCommand(Guid accountId, string email, string name, decimal initialBalance)
        {
            AccountId = accountId;
            Email = email;
            Name = name;
            InitialBalance = initialBalance;
        }
    }

    public class DepositFundsCommand : ICommand
    {
        public Guid AccountId { get; set; }
        public decimal Amount { get; set; }

        public DepositFundsCommand(Guid accountId, decimal amount)
        {
            AccountId = accountId;
            Amount = amount;
        }
    }

    public class WithdrawFundsCommand : ICommand
    {
        public Guid AccountId { get; set; }
        public decimal Amount { get; set; }

        public WithdrawFundsCommand(Guid accountId, decimal amount)
        {
            AccountId = accountId;
            Amount = amount;
        }
    }
}
