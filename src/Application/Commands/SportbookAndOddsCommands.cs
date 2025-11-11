using System;
using BettingSystem.Application.CQRS;

namespace BettingSystem.Application.Commands
{
    /// <summary>
    /// Commands for Sportsbooks and Odds Engine.
    /// </summary>

    // Sportsbook Commands
    public class CreateSportbookCommand : ICommand
    {
        public Guid SportbookId { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }

        public CreateSportbookCommand(Guid sportbookId, string name, string country)
        {
            SportbookId = sportbookId;
            Name = name;
            Country = country;
        }
    }

    public class PlaceBetCommand : ICommand
    {
        public Guid SportbookId { get; set; }
        public Guid BetId { get; set; }
        public Guid AccountId { get; set; }
        public string EventKey { get; set; }
        public string Selection { get; set; }
        public decimal Odds { get; set; }
        public decimal StakeAmount { get; set; }

        public PlaceBetCommand(Guid sportbookId, Guid betId, Guid accountId, string eventKey,
            string selection, decimal odds, decimal stakeAmount)
        {
            SportbookId = sportbookId;
            BetId = betId;
            AccountId = accountId;
            EventKey = eventKey;
            Selection = selection;
            Odds = odds;
            StakeAmount = stakeAmount;
        }
    }

    // Odds Engine Commands
    public class CreateOddsMarketCommand : ICommand
    {
        public Guid MarketId { get; set; }
        public string EventKey { get; set; }
        public string Sport { get; set; }
        public DateTime EventTime { get; set; }

        public CreateOddsMarketCommand(Guid marketId, string eventKey, string sport, DateTime eventTime)
        {
            MarketId = marketId;
            EventKey = eventKey;
            Sport = sport;
            EventTime = eventTime;
        }
    }

    public class UpdateOddsCommand : ICommand
    {
        public Guid MarketId { get; set; }
        public string Selection { get; set; }
        public decimal OldOdds { get; set; }
        public decimal NewOdds { get; set; }
        public decimal BackVolume { get; set; }
        public decimal LayVolume { get; set; }

        public UpdateOddsCommand(Guid marketId, string selection, decimal oldOdds, decimal newOdds,
            decimal backVolume, decimal layVolume)
        {
            MarketId = marketId;
            Selection = selection;
            OldOdds = oldOdds;
            NewOdds = newOdds;
            BackVolume = backVolume;
            LayVolume = layVolume;
        }
    }

    public class SuspendMarketCommand : ICommand
    {
        public Guid MarketId { get; set; }
        public string Reason { get; set; }

        public SuspendMarketCommand(Guid marketId, string reason)
        {
            MarketId = marketId;
            Reason = reason;
        }
    }
}
