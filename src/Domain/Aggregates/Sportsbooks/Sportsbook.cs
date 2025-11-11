using System;
using System.Collections.Generic;
using BettingSystem.Domain.Events;

namespace BettingSystem.Domain.Aggregates.Sportsbooks
{
    /// <summary>
    /// Sportsbook aggregate root using Event Sourcing.
    /// Manages bets, odds tracking, and liability calculation.
    /// </summary>
    public class Sportsbook : AggregateRoot
    {
        public string Name { get; private set; } = string.Empty;
        public string Country { get; private set; } = string.Empty;
        public decimal TotalLiability { get; private set; }
        public List<(Guid BetId, Guid AccountId, decimal Stake, decimal Odds, string Selection)> ActiveBets { get; private set; } = new();

        internal Sportsbook() { }

        public static Sportsbook CreateNew(Guid sportbookId, string name, string country)
        {
            var sportsbook = new Sportsbook { Id = sportbookId };
            sportsbook.RaiseEvent(new SportbookCreatedEvent(sportbookId, name, country));
            return sportsbook;
        }

        public void PlaceBet(Guid betId, Guid accountId, string eventKey, string selection, decimal odds, decimal stakeAmount)
        {
            if (odds <= 0)
                throw new InvalidOperationException("Odds must be positive");

            if (stakeAmount <= 0)
                throw new InvalidOperationException("Stake amount must be positive");

            var liabilityIncrease = stakeAmount * (odds - 1);
            RaiseEvent(new BetPlacedEvent(Id, betId, accountId, eventKey, selection, odds, stakeAmount));

            var liability = new SportbookLiabilityUpdatedEvent(Id, TotalLiability + liabilityIncrease);
            RaiseEvent(liability);
        }

        public void SettleBet(Guid betId, bool isWin, decimal winAmount)
        {
            RaiseEvent(new BetSettledEvent(Id, betId, isWin, winAmount));
        }

        protected override void ApplyEvent(DomainEvent domainEvent)
        {
            switch (domainEvent)
            {
                case SportbookCreatedEvent e:
                    Id = e.SportbookId;
                    Name = e.Name;
                    Country = e.Country;
                    TotalLiability = 0;
                    break;

                case BetPlacedEvent e:
                    ActiveBets.Add((e.BetId, e.AccountId, e.StakeAmount, e.Odds, e.Selection));
                    break;

                case BetSettledEvent e:
                    ActiveBets.RemoveAll(b => b.BetId == e.BetId);
                    if (e.IsWin)
                        TotalLiability -= e.WinAmount;
                    break;

                case SportbookLiabilityUpdatedEvent e:
                    TotalLiability = e.TotalLiability;
                    break;
            }
        }
    }
}
