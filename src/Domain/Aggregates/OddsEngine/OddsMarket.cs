using System;
using System.Collections.Generic;
using BettingSystem.Domain.Events;

namespace BettingSystem.Domain.Aggregates.OddsEngine
{
    /// <summary>
    /// OddsMarket aggregate root using Event Sourcing.
    /// Manages real-time odds calculation and updates.
    /// </summary>
    public class OddsMarket : AggregateRoot
    {
        public string EventKey { get; private set; } = string.Empty;
        public string Sport { get; private set; } = string.Empty;
        public DateTime EventTime { get; private set; }
        public bool IsActive { get; private set; }
        public bool IsSuspended { get; private set; }
        public Dictionary<string, decimal> CurrentOdds { get; private set; } = new();
        public Dictionary<string, (decimal Back, decimal Lay)> VolumeTracking { get; private set; } = new();

        internal OddsMarket() { }

        public static OddsMarket CreateNew(Guid marketId, string eventKey, string sport, DateTime eventTime)
        {
            var market = new OddsMarket { Id = marketId };
            market.RaiseEvent(new OddsMarketCreatedEvent(marketId, eventKey, sport, eventTime));
            return market;
        }

        public void UpdateOdds(string selection, decimal oldOdds, decimal newOdds,
            decimal backVolume, decimal layVolume)
        {
            if (IsSuspended)
                throw new InvalidOperationException("Market is suspended. Cannot update odds.");

            if (newOdds <= 0)
                throw new InvalidOperationException("Odds must be positive");

            RaiseEvent(new OddsUpdatedEvent(Id, selection, oldOdds, newOdds, backVolume, layVolume));
        }

        public void SuspendMarket(string reason)
        {
            if (IsSuspended)
                throw new InvalidOperationException("Market is already suspended");

            RaiseEvent(new MarketSuspendedEvent(Id, reason));
        }

        public void ActivateMarket()
        {
            if (IsActive && !IsSuspended)
                throw new InvalidOperationException("Market is already active");

            RaiseEvent(new MarketActivatedEvent(Id));
        }

        protected override void ApplyEvent(DomainEvent domainEvent)
        {
            switch (domainEvent)
            {
                case OddsMarketCreatedEvent e:
                    Id = e.MarketId;
                    EventKey = e.EventKey;
                    Sport = e.Sport;
                    EventTime = e.EventTime;
                    IsActive = true;
                    IsSuspended = false;
                    break;

                case OddsUpdatedEvent e:
                    CurrentOdds[e.Selection] = e.NewOdds;
                    VolumeTracking[e.Selection] = (e.BackVolumeAtOldOdds, e.LayVolumeAtOldOdds);
                    break;

                case MarketSuspendedEvent e:
                    IsSuspended = true;
                    IsActive = false;
                    break;

                case MarketActivatedEvent e:
                    IsSuspended = false;
                    IsActive = true;
                    break;
            }
        }
    }
}
