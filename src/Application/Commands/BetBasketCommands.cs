using System;
using System.Collections.Generic;
using BettingSystem.Application.CQRS;

namespace BettingSystem.Application.Commands
{
    /// <summary>
    /// Commands for BetBasket operations
    /// </summary>

    public class CreateBetBasketCommand : ICommand
    {
        public Guid BasketId { get; set; }
        public Guid AccountId { get; set; }

        public CreateBetBasketCommand(Guid basketId, Guid accountId)
        {
            BasketId = basketId;
            AccountId = accountId;
        }
    }

    public class AddBetToBasketCommand : ICommand
    {
        public Guid BasketId { get; set; }
        public Guid BetId { get; set; }
        public string EventKey { get; set; }
        public string Selection { get; set; }
        public decimal Odds { get; set; }
        public decimal StakeAmount { get; set; }
        public string BetType { get; set; }

        public AddBetToBasketCommand(Guid basketId, Guid betId, string eventKey, string selection,
            decimal odds, decimal stakeAmount, string betType)
        {
            BasketId = basketId;
            BetId = betId;
            EventKey = eventKey;
            Selection = selection;
            Odds = odds;
            StakeAmount = stakeAmount;
            BetType = betType;
        }
    }

    public class RemoveBetFromBasketCommand : ICommand
    {
        public Guid BasketId { get; set; }
        public Guid BetId { get; set; }

        public RemoveBetFromBasketCommand(Guid basketId, Guid betId)
        {
            BasketId = basketId;
            BetId = betId;
        }
    }

    public class ClearBasketCommand : ICommand
    {
        public Guid BasketId { get; set; }

        public ClearBasketCommand(Guid basketId)
        {
            BasketId = basketId;
        }
    }

    public class SubmitBasketCommand : ICommand
    {
        public Guid BasketId { get; set; }
        public Guid AccountId { get; set; }

        public SubmitBasketCommand(Guid basketId, Guid accountId)
        {
            BasketId = basketId;
            AccountId = accountId;
        }
    }
}
