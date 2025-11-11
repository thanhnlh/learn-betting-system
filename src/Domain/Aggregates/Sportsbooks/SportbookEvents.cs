using System;
using BettingSystem.Domain.Events;

namespace BettingSystem.Domain.Aggregates.Sportsbooks
{
    /// <summary>
    /// Events for the Sportsbook aggregate.
    /// </summary>

    public class SportbookCreatedEvent : DomainEvent
    {
        public Guid SportbookId { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }

        public SportbookCreatedEvent(Guid sportbookId, string name, string country)
        {
            SportbookId = sportbookId;
            Name = name;
            Country = country;
        }
    }

    public class BetPlacedEvent : DomainEvent
    {
        public Guid SportbookId { get; set; }
        public Guid BetId { get; set; }
        public Guid AccountId { get; set; }
        public string EventKey { get; set; }
        public string Selection { get; set; }
        public decimal Odds { get; set; }
        public decimal StakeAmount { get; set; }
        public DateTime PlacedAt { get; set; }

        public BetPlacedEvent(Guid sportbookId, Guid betId, Guid accountId, string eventKey,
            string selection, decimal odds, decimal stakeAmount)
        {
            SportbookId = sportbookId;
            BetId = betId;
            AccountId = accountId;
            EventKey = eventKey;
            Selection = selection;
            Odds = odds;
            StakeAmount = stakeAmount;
            PlacedAt = DateTime.UtcNow;
        }
    }

    public class BetSettledEvent : DomainEvent
    {
        public Guid SportbookId { get; set; }
        public Guid BetId { get; set; }
        public bool IsWin { get; set; }
        public decimal WinAmount { get; set; }
        public DateTime SettledAt { get; set; }

        public BetSettledEvent(Guid sportbookId, Guid betId, bool isWin, decimal winAmount)
        {
            SportbookId = sportbookId;
            BetId = betId;
            IsWin = isWin;
            WinAmount = winAmount;
            SettledAt = DateTime.UtcNow;
        }
    }

    public class SportbookLiabilityUpdatedEvent : DomainEvent
    {
        public Guid SportbookId { get; set; }
        public decimal TotalLiability { get; set; }
        public decimal UpdatedAt { get; set; }

        public SportbookLiabilityUpdatedEvent(Guid sportbookId, decimal totalLiability)
        {
            SportbookId = sportbookId;
            TotalLiability = totalLiability;
            UpdatedAt = DateTime.UtcNow.Ticks;
        }
    }
}
