using System;
using System.Threading.Tasks;
using BettingSystem.Application.CQRS;
using BettingSystem.Domain.Events;
using BettingSystem.Domain.Aggregates;

namespace BettingSystem.Application.Commands
{
    /// <summary>
    /// Command handlers for Account operations.
    /// These handlers implement the business logic and persist events.
    /// </summary>

    public class CreateAccountCommandHandler : ICommandHandler<CreateAccountCommand>
    {
        private readonly IEventStore _eventStore;

        public CreateAccountCommandHandler(IEventStore eventStore)
        {
            _eventStore = eventStore;
        }

        public async Task HandleAsync(CreateAccountCommand command)
        {
            var account = Account.CreateNew(command.AccountId, command.Email, command.Name, command.InitialBalance);

            foreach (var @event in account.GetUncommittedEvents())
            {
                await _eventStore.AppendEventAsync(account.Id, @event);
            }

            account.ClearUncommittedEvents();
        }
    }

    public class DepositFundsCommandHandler : ICommandHandler<DepositFundsCommand>
    {
        private readonly IEventStore _eventStore;

        public DepositFundsCommandHandler(IEventStore eventStore)
        {
            _eventStore = eventStore;
        }

        public async Task HandleAsync(DepositFundsCommand command)
        {
            var events = await _eventStore.GetEventsAsync(command.AccountId);
            var account = new Account();
            account.LoadFromHistory(events);

            account.Deposit(command.Amount);

            foreach (var @event in account.GetUncommittedEvents())
            {
                await _eventStore.AppendEventAsync(account.Id, @event);
            }

            account.ClearUncommittedEvents();
        }
    }

    public class WithdrawFundsCommandHandler : ICommandHandler<WithdrawFundsCommand>
    {
        private readonly IEventStore _eventStore;

        public WithdrawFundsCommandHandler(IEventStore eventStore)
        {
            _eventStore = eventStore;
        }

        public async Task HandleAsync(WithdrawFundsCommand command)
        {
            var events = await _eventStore.GetEventsAsync(command.AccountId);
            var account = new Account();
            account.LoadFromHistory(events);

            account.Withdraw(command.Amount);

            foreach (var @event in account.GetUncommittedEvents())
            {
                await _eventStore.AppendEventAsync(account.Id, @event);
            }

            account.ClearUncommittedEvents();
        }
    }
}
