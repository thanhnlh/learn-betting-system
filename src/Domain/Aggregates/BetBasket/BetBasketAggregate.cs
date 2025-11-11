using System;
using System.Collections.Generic;
using System.Linq;
using BettingSystem.Domain.Events;
using BettingSystem.Infrastructure.RateLimiting;

namespace BettingSystem.Domain.Aggregates.BetBasket
{
    /// <summary>
    /// BetItem represents a single bet in the basket
    /// </summary>
    public class BetItem
    {
        public Guid BetId { get; set; }
        public string EventKey { get; set; }
        public string Selection { get; set; }
        public decimal Odds { get; set; }
        public decimal StakeAmount { get; set; }
        public string BetType { get; set; } // Win, Place, Exacta, Trifecta, etc.
        public DateTime AddedAt { get; set; }

        public decimal PotentialReturn => StakeAmount * Odds;

        public BetItem(Guid betId, string eventKey, string selection, decimal odds,
            decimal stakeAmount, string betType)
        {
            BetId = betId;
            EventKey = eventKey;
            Selection = selection;
            Odds = odds;
            StakeAmount = stakeAmount;
            BetType = betType;
            AddedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// BetBasket aggregate root - Shopping cart for bets
    /// Manages a collection of bets that can be placed together
    /// Enforces rate limiting using Token Bucket algorithm
    /// </summary>
    public class BetBasketAggregate : AggregateRoot
    {
        public Guid AccountId { get; private set; }
        public List<BetItem> Items { get; private set; } = new();
        public DateTime CreatedAt { get; private set; }
        public DateTime? SubmittedAt { get; private set; }
        public bool IsSubmitted { get; private set; }

        internal BetBasketAggregate() { }

        public static BetBasketAggregate CreateNew(Guid basketId, Guid accountId)
        {
            var basket = new BetBasketAggregate { Id = basketId };
            basket.RaiseEvent(new BetBasketCreatedEvent(basketId, accountId));
            return basket;
        }

        public void AddBet(Guid betId, string eventKey, string selection, decimal odds,
            decimal stakeAmount, string betType)
        {
            if (IsSubmitted)
                throw new InvalidOperationException("Cannot add bets to a submitted basket");

            if (odds <= 0)
                throw new InvalidOperationException("Odds must be positive");

            if (stakeAmount <= 0)
                throw new InvalidOperationException("Stake amount must be positive");

            // Check if bet already exists
            if (Items.Any(b => b.BetId == betId))
                throw new InvalidOperationException("Bet already exists in basket");

            RaiseEvent(new BetAddedToBasketEvent(Id, betId, eventKey, selection, odds,
                stakeAmount, betType));
        }

        public void RemoveBet(Guid betId)
        {
            if (IsSubmitted)
                throw new InvalidOperationException("Cannot remove bets from a submitted basket");

            if (!Items.Any(b => b.BetId == betId))
                throw new InvalidOperationException("Bet not found in basket");

            RaiseEvent(new BetRemovedFromBasketEvent(Id, betId));
        }

        public void ClearBasket()
        {
            if (IsSubmitted)
                throw new InvalidOperationException("Cannot clear a submitted basket");

            if (Items.Count > 0)
            {
                var betsRemoved = Items.Count;
                RaiseEvent(new BasketClearedEvent(Id, betsRemoved));
            }
        }

        public void SubmitBasket()
        {
            if (IsSubmitted)
                throw new InvalidOperationException("Basket already submitted");

            if (Items.Count == 0)
                throw new InvalidOperationException("Cannot submit empty basket");

            var totalStake = Items.Sum(b => b.StakeAmount);
            var potentialReturn = Items.Sum(b => b.PotentialReturn);

            RaiseEvent(new BasketSubmittedEvent(Id, AccountId,
                Items.Select(b => b.BetId).ToList(), totalStake, potentialReturn));
        }

        public decimal GetTotalStake()
        {
            return Items.Sum(b => b.StakeAmount);
        }

        public decimal GetPotentialReturn()
        {
            return Items.Sum(b => b.PotentialReturn);
        }

        public int GetBetCount()
        {
            return Items.Count;
        }

        public void RecordRateLimitExceeded(string operation, int tokensRequired, int tokensAvailable)
        {
            RaiseEvent(new BetBasketRateLimitExceededEvent(Id, AccountId, operation,
                tokensRequired, tokensAvailable));
        }

        protected override void ApplyEvent(DomainEvent domainEvent)
        {
            switch (domainEvent)
            {
                case BetBasketCreatedEvent e:
                    Id = e.BasketId;
                    AccountId = e.AccountId;
                    CreatedAt = e.CreatedAt;
                    IsSubmitted = false;
                    break;

                case BetAddedToBasketEvent e:
                    var betItem = new BetItem(e.BetId, e.EventKey, e.Selection, e.Odds,
                        e.StakeAmount, e.BetType);
                    Items.Add(betItem);
                    break;

                case BetRemovedFromBasketEvent e:
                    Items.RemoveAll(b => b.BetId == e.BetId);
                    break;

                case BasketClearedEvent e:
                    Items.Clear();
                    break;

                case BasketSubmittedEvent e:
                    IsSubmitted = true;
                    SubmittedAt = e.SubmittedAt;
                    break;

                case BetBasketRateLimitExceededEvent e:
                    // Log rate limit event but don't modify state
                    break;
            }
        }
    }
}
