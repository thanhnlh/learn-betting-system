using System;
using System.Collections.Generic;
using BettingSystem.Domain.Events;

namespace BettingSystem.Domain
{
    /// <summary>
    /// Base class for aggregate roots that use Event Sourcing.
    /// Aggregates are responsible for maintaining domain invariants and publishing events.
    /// </summary>
    public abstract class AggregateRoot
    {
        public Guid Id { get; protected set; }
        public int Version { get; protected set; }

        private readonly List<DomainEvent> _uncommittedEvents = new();

        protected void RaiseEvent(DomainEvent domainEvent)
        {
            ApplyEvent(domainEvent);
            _uncommittedEvents.Add(domainEvent);
        }

        protected abstract void ApplyEvent(DomainEvent domainEvent);

        public List<DomainEvent> GetUncommittedEvents()
        {
            return _uncommittedEvents;
        }

        public void ClearUncommittedEvents()
        {
            _uncommittedEvents.Clear();
        }

        public void LoadFromHistory(List<DomainEvent> history)
        {
            foreach (var @event in history)
            {
                ApplyEvent(@event);
                Version = @event.Version;
            }
        }
    }
}
