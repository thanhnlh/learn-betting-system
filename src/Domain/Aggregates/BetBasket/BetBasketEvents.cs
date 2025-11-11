using System;
using System.Collections.Generic;
using BettingSystem.Domain.Events;

namespace BettingSystem.Domain.Aggregates.BetBasket
{
    /// <summary>
    /// Events for the BetBasket aggregate
    /// </summary>

    public class BetBasketCreatedEvent : DomainEvent
    {
        public Guid BasketId { get; set; }
        public Guid AccountId { get; set; }
        public DateTime CreatedAt { get; set; }

        public BetBasketCreatedEvent(Guid basketId, Guid accountId)
        {
            BasketId = basketId;
            AccountId = accountId;
            CreatedAt = DateTime.UtcNow;
        }
    }

    public class BetAddedToBasketEvent : DomainEvent
    {
        public Guid BasketId { get; set; }
        public Guid BetId { get; set; }
        public string EventKey { get; set; }
        public string Selection { get; set; }
        public decimal Odds { get; set; }
        public decimal StakeAmount { get; set; }
        public string BetType { get; set; } // e.g., "Win", "Place", "Exacta"
        public DateTime AddedAt { get; set; }

        public BetAddedToBasketEvent(Guid basketId, Guid betId, string eventKey, string selection,
            decimal odds, decimal stakeAmount, string betType)
        {
            BasketId = basketId;
            BetId = betId;
            EventKey = eventKey;
            Selection = selection;
            Odds = odds;
            StakeAmount = stakeAmount;
            BetType = betType;
            AddedAt = DateTime.UtcNow;
        }
    }

    public class BetRemovedFromBasketEvent : DomainEvent
    {
        public Guid BasketId { get; set; }
        public Guid BetId { get; set; }
        public DateTime RemovedAt { get; set; }

        public BetRemovedFromBasketEvent(Guid basketId, Guid betId)
        {
            BasketId = basketId;
            BetId = betId;
            RemovedAt = DateTime.UtcNow;
        }
    }

    public class BasketClearedEvent : DomainEvent
    {
        public Guid BasketId { get; set; }
        public int BetsRemoved { get; set; }
        public DateTime ClearedAt { get; set; }

        public BasketClearedEvent(Guid basketId, int betsRemoved)
        {
            BasketId = basketId;
            BetsRemoved = betsRemoved;
            ClearedAt = DateTime.UtcNow;
        }
    }

    public class BasketSubmittedEvent : DomainEvent
    {
        public Guid BasketId { get; set; }
        public Guid AccountId { get; set; }
        public List<Guid> BetIds { get; set; }
        public decimal TotalStake { get; set; }
        public decimal PotentialReturn { get; set; }
        public DateTime SubmittedAt { get; set; }

        public BasketSubmittedEvent(Guid basketId, Guid accountId, List<Guid> betIds,
            decimal totalStake, decimal potentialReturn)
        {
            BasketId = basketId;
            AccountId = accountId;
            BetIds = betIds;
            TotalStake = totalStake;
            PotentialReturn = potentialReturn;
            SubmittedAt = DateTime.UtcNow;
        }
    }

    public class BetBasketRateLimitExceededEvent : DomainEvent
    {
        public Guid BasketId { get; set; }
        public Guid AccountId { get; set; }
        public string Operation { get; set; }
        public int TokensRequired { get; set; }
        public int TokensAvailable { get; set; }
        public new DateTime OccurredAt { get; set; }

        public BetBasketRateLimitExceededEvent(Guid basketId, Guid accountId, string operation,
            int tokensRequired, int tokensAvailable)
        {
            BasketId = basketId;
            AccountId = accountId;
            Operation = operation;
            TokensRequired = tokensRequired;
            TokensAvailable = tokensAvailable;
            OccurredAt = DateTime.UtcNow;
        }
    }
}
