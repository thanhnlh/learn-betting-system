using System;
using System.Threading.Tasks;
using BettingSystem.Application.CQRS;
using BettingSystem.Domain.Events;
using BettingSystem.Domain.Aggregates;

namespace BettingSystem.Application.Queries
{
    /// <summary>
    /// Query handlers for Account data retrieval.
    /// These handlers read data from the event store or a read model.
    /// </summary>

    public class GetAccountBalanceQueryHandler : IQueryHandler<GetAccountBalanceQuery, decimal>
    {
        private readonly IEventStore _eventStore;

        public GetAccountBalanceQueryHandler(IEventStore eventStore)
        {
            _eventStore = eventStore;
        }

        public async Task<decimal> HandleAsync(GetAccountBalanceQuery query)
        {
            var events = await _eventStore.GetEventsAsync(query.AccountId);
            var account = new Account();
            account.LoadFromHistory(events);
            return account.Balance;
        }
    }

    public class GetAccountDetailsQueryHandler : IQueryHandler<GetAccountDetailsQuery, AccountDetailDto>
    {
        private readonly IEventStore _eventStore;

        public GetAccountDetailsQueryHandler(IEventStore eventStore)
        {
            _eventStore = eventStore;
        }

        public async Task<AccountDetailDto> HandleAsync(GetAccountDetailsQuery query)
        {
            var events = await _eventStore.GetEventsAsync(query.AccountId);
            if (events.Count == 0)
                throw new InvalidOperationException($"Account {query.AccountId} not found");

            var account = new Account();
            account.LoadFromHistory(events);

            return new AccountDetailDto
            {
                AccountId = account.Id,
                Email = account.Email,
                Name = account.Name,
                Balance = account.Balance
            };
        }
    }
}
