using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BettingSystem.Domain.Events
{
    /// <summary>
    /// In-memory event store for demonstration purposes.
    /// In production, use a proper database like EventStoreDB or SQL Server.
    /// </summary>
    public interface IEventStore
    {
        Task AppendEventAsync(Guid aggregateId, DomainEvent domainEvent);
        Task<List<DomainEvent>> GetEventsAsync(Guid aggregateId);
        Task<List<DomainEvent>> GetAllEventsAsync();
    }

    public class InMemoryEventStore : IEventStore
    {
        private readonly Dictionary<Guid, List<DomainEvent>> _events = new();

        public Task AppendEventAsync(Guid aggregateId, DomainEvent domainEvent)
        {
            if (!_events.ContainsKey(aggregateId))
            {
                _events[aggregateId] = new List<DomainEvent>();
            }

            domainEvent.Version = _events[aggregateId].Count + 1;
            _events[aggregateId].Add(domainEvent);
            return Task.CompletedTask;
        }

        public Task<List<DomainEvent>> GetEventsAsync(Guid aggregateId)
        {
            if (!_events.ContainsKey(aggregateId))
            {
                return Task.FromResult(new List<DomainEvent>());
            }

            return Task.FromResult(_events[aggregateId].ToList());
        }

        public Task<List<DomainEvent>> GetAllEventsAsync()
        {
            return Task.FromResult(_events.Values.SelectMany(x => x).ToList());
        }
    }
}
