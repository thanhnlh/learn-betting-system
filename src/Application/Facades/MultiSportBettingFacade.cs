using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BettingSystem.Domain.Sports;
using BettingSystem.Domain.Sports.Factories;

namespace BettingSystem.Application.Facades
{
    /// <summary>
    /// Multi-Sport Betting Facade
    /// Provides simplified interface for complex multi-sport betting operations
    /// Hides factory, rules calculation, and validation complexity from clients
    /// </summary>
    public interface IMultiSportBettingFacade
    {
        /// <summary>
        /// Place a single game bet with automatic rule validation
        /// </summary>
        Task<BetPlacementResult> PlaceSingleBetAsync(Guid accountId, Guid sportbookId,
            SportType sport, string eventName, string selection, string selectionType,
            decimal odds, decimal stake);

        /// <summary>
        /// Place a parlay bet (multiple games, all must win)
        /// </summary>
        Task<BetPlacementResult> PlaceParlayBetAsync(Guid accountId, Guid sportbookId,
            List<GameSelection> games, decimal totalStake);

        /// <summary>
        /// Place a teaser bet with adjusted odds
        /// </summary>
        Task<BetPlacementResult> PlaceTeaserBetAsync(Guid accountId, Guid sportbookId,
            List<GameSelection> games, decimal totalStake);

        /// <summary>
        /// Get bet status and details
        /// </summary>
        Task<MultiGameBet> GetBetDetailsAsync(Guid betId);

        /// <summary>
        /// Validate multi-sport bet before placement
        /// </summary>
        ValidationResult ValidateMultiSportBet(List<GameSelection> games, BetType betType);

        /// <summary>
        /// Get supported sports list
        /// </summary>
        List<SportType> GetSupportedSports();

        /// <summary>
        /// Get sport rules for specific sport
        /// </summary>
        ISportRules GetSportRules(SportType sport);
    }

    /// <summary>
    /// Result of bet placement
    /// </summary>
    public class BetPlacementResult
    {
        public bool Success { get; set; }
        public Guid? BetId { get; set; }
        public MultiGameBet? Bet { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new();

        public static BetPlacementResult SuccessResult(MultiGameBet bet)
        {
            return new BetPlacementResult
            {
                Success = true,
                BetId = bet.BetId,
                Bet = bet,
                Message = "Bet placed successfully"
            };
        }

        public static BetPlacementResult FailureResult(string message, params string[] errors)
        {
            return new BetPlacementResult
            {
                Success = false,
                Message = message,
                Errors = new List<string>(errors)
            };
        }
    }

    /// <summary>
    /// Concrete implementation of Multi-Sport Betting Facade
    /// </summary>
    public class MultiSportBettingFacade : IMultiSportBettingFacade
    {
        private readonly ISportRulesFactory _rulesFactory;
        private readonly Dictionary<BetType, IBetCalculationStrategy> _calculationStrategies;

        public MultiSportBettingFacade()
        {
            _rulesFactory = SportRulesFactoryExtensions.CreateDefault();

            // Initialize calculation strategies for different bet types
            _calculationStrategies = new Dictionary<BetType, IBetCalculationStrategy>
            {
                { BetType.Single, new SingleBetCalculation() },
                { BetType.Parlay, new ParlayBetCalculation() },
                { BetType.Teaser, new TeaserBetCalculation() }
            };
        }

        public async Task<BetPlacementResult> PlaceSingleBetAsync(Guid accountId, Guid sportbookId,
            SportType sport, string eventName, string selection, string selectionType,
            decimal odds, decimal stake)
        {
            try
            {
                // Get sport rules using factory
                var rules = _rulesFactory.CreateRules(sport);

                // Validate using sport-specific rules
                var validation = rules.ValidateBet(odds, stake, selectionType);
                if (!validation.IsValid)
                {
                    return BetPlacementResult.FailureResult(validation.Message, validation.Errors.ToArray());
                }

                // Create game selection
                var gameSelection = new GameSelection
                {
                    GameId = Guid.NewGuid(),
                    Sport = sport,
                    EventName = eventName,
                    SelectionName = selection,
                    SelectionType = selectionType,
                    Odds = odds,
                    Rules = rules,
                    EventTime = DateTime.UtcNow.AddHours(2)
                };

                // Create multi-game bet with single game
                var bet = new MultiGameBet
                {
                    Type = BetType.Single,
                    Games = new List<GameSelection> { gameSelection },
                    TotalStake = stake,
                    CalculatedOdds = odds,
                    PotentialWinnings = rules.CalculateWinnings(odds, stake),
                    TotalLiability = rules.CalculateLiability(odds, stake)
                };

                // Simulate async operation (in production, this would call event store)
                await Task.Delay(10);

                return BetPlacementResult.SuccessResult(bet);
            }
            catch (Exception ex)
            {
                return BetPlacementResult.FailureResult($"Error placing bet: {ex.Message}", ex.Message);
            }
        }

        public async Task<BetPlacementResult> PlaceParlayBetAsync(Guid accountId, Guid sportbookId,
            List<GameSelection> games, decimal totalStake)
        {
            try
            {
                // Validate parlay combination
                var validation = ValidateMultiSportBet(games, BetType.Parlay);
                if (!validation.IsValid)
                {
                    return BetPlacementResult.FailureResult(validation.Message, validation.Errors.ToArray());
                }

                // Use parlay calculation strategy
                var strategy = _calculationStrategies[BetType.Parlay];

                var combinedOdds = strategy.CalculateCombinedOdds(games);
                var totalLiability = strategy.CalculateTotalLiability(games, totalStake);
                var potentialWinnings = totalStake * combinedOdds;

                // Create parlay bet
                var bet = new MultiGameBet
                {
                    Type = BetType.Parlay,
                    Games = games,
                    TotalStake = totalStake,
                    CalculatedOdds = combinedOdds,
                    PotentialWinnings = potentialWinnings,
                    TotalLiability = totalLiability
                };

                await Task.Delay(10);
                return BetPlacementResult.SuccessResult(bet);
            }
            catch (Exception ex)
            {
                return BetPlacementResult.FailureResult($"Error placing parlay: {ex.Message}", ex.Message);
            }
        }

        public async Task<BetPlacementResult> PlaceTeaserBetAsync(Guid accountId, Guid sportbookId,
            List<GameSelection> games, decimal totalStake)
        {
            try
            {
                // Validate teaser combination
                var validation = ValidateMultiSportBet(games, BetType.Teaser);
                if (!validation.IsValid)
                {
                    return BetPlacementResult.FailureResult(validation.Message, validation.Errors.ToArray());
                }

                // Use teaser calculation strategy
                var strategy = _calculationStrategies[BetType.Teaser];

                var combinedOdds = strategy.CalculateCombinedOdds(games);
                var totalLiability = strategy.CalculateTotalLiability(games, totalStake);
                var potentialWinnings = totalStake * combinedOdds;

                // Create teaser bet
                var bet = new MultiGameBet
                {
                    Type = BetType.Teaser,
                    Games = games,
                    TotalStake = totalStake,
                    CalculatedOdds = combinedOdds,
                    PotentialWinnings = potentialWinnings,
                    TotalLiability = totalLiability
                };

                await Task.Delay(10);
                return BetPlacementResult.SuccessResult(bet);
            }
            catch (Exception ex)
            {
                return BetPlacementResult.FailureResult($"Error placing teaser: {ex.Message}", ex.Message);
            }
        }

        public async Task<MultiGameBet> GetBetDetailsAsync(Guid betId)
        {
            // Simulate retrieval from event store
            await Task.Delay(10);
            return new MultiGameBet { BetId = betId };
        }

        public ValidationResult ValidateMultiSportBet(List<GameSelection> games, BetType betType)
        {
            var errors = new List<string>();

            if (!games.Any())
                errors.Add("Bet must contain at least one game");

            if (betType == BetType.Parlay || betType == BetType.Teaser)
            {
                if (games.Count < 2)
                    errors.Add($"{betType} must contain at least 2 games");

                // Validate each game with its sport rules using minimum valid stake
                foreach (var game in games)
                {
                    var (minStake, _) = game.Rules.GetStakeLimits();
                    var validation = game.Rules.ValidateBet(game.Odds, minStake, game.SelectionType);
                    if (!validation.IsValid)
                        errors.Add($"Game '{game.EventName}': {validation.Message}");
                }
            }

            return errors.Any()
                ? ValidationResult.Failure("Multi-sport bet validation failed", errors.ToArray())
                : ValidationResult.Success();
        }

        public List<SportType> GetSupportedSports()
        {
            return _rulesFactory.GetSupportedSports();
        }

        public ISportRules GetSportRules(SportType sport)
        {
            return _rulesFactory.CreateRules(sport);
        }
    }
}
