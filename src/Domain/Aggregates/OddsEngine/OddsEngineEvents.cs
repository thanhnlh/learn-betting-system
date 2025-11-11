using System;
using BettingSystem.Domain.Events;

namespace BettingSystem.Domain.Aggregates.OddsEngine
{
    /// <summary>
    /// Events for the Odds Engine aggregate.
    /// </summary>

    public class OddsMarketCreatedEvent : DomainEvent
    {
        public Guid MarketId { get; set; }
        public string EventKey { get; set; }
        public string Sport { get; set; }
        public DateTime EventTime { get; set; }

        public OddsMarketCreatedEvent(Guid marketId, string eventKey, string sport, DateTime eventTime)
        {
            MarketId = marketId;
            EventKey = eventKey;
            Sport = sport;
            EventTime = eventTime;
        }
    }

    public class OddsUpdatedEvent : DomainEvent
    {
        public Guid MarketId { get; set; }
        public string Selection { get; set; }
        public decimal OldOdds { get; set; }
        public decimal NewOdds { get; set; }
        public decimal BackVolumeAtOldOdds { get; set; }
        public decimal LayVolumeAtOldOdds { get; set; }
        public DateTime UpdatedAt { get; set; }

        public OddsUpdatedEvent(Guid marketId, string selection, decimal oldOdds, decimal newOdds,
            decimal backVolume, decimal layVolume)
        {
            MarketId = marketId;
            Selection = selection;
            OldOdds = oldOdds;
            NewOdds = newOdds;
            BackVolumeAtOldOdds = backVolume;
            LayVolumeAtOldOdds = layVolume;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public class MarketSuspendedEvent : DomainEvent
    {
        public Guid MarketId { get; set; }
        public string Reason { get; set; }

        public MarketSuspendedEvent(Guid marketId, string reason)
        {
            MarketId = marketId;
            Reason = reason;
        }
    }

    public class MarketActivatedEvent : DomainEvent
    {
        public Guid MarketId { get; set; }

        public MarketActivatedEvent(Guid marketId)
        {
            MarketId = marketId;
        }
    }
}
