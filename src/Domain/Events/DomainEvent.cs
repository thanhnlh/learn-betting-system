using System;

namespace BettingSystem.Domain.Events
{
    /// <summary>
    /// Base class for all domain events in the system.
    /// Events represent something that has happened in the domain.
    /// </summary>
    public abstract class DomainEvent
    {
        public Guid EventId { get; } = Guid.NewGuid();
        public DateTime OccurredAt { get; } = DateTime.UtcNow;
        public int Version { get; set; }
    }
}
