using System;
using System.Collections.Generic;
using System.Linq;

namespace BettingSystem.Domain.Sports
{
    /// <summary>
    /// Bet type enumeration for different betting strategies
    /// </summary>
    public enum BetType
    {
        Single,      // Simple single game bet
        Parlay,      // Multiple games, all must win
        Teaser,      // Adjust odds by spread amount
        PropBet,     // Proposition/special bets
        LiveBet,     // In-game live betting
        SystemBet    // Combination of parlays
    }

    /// <summary>
    /// Represents a single game selection with its odds and rules
    /// </summary>
    public class GameSelection
    {
        public Guid GameId { get; set; }
        public SportType Sport { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string SelectionName { get; set; } = string.Empty;
        public string SelectionType { get; set; } = string.Empty;
        public decimal Odds { get; set; }
        public ISportRules Rules { get; set; } = null!;
        public DateTime EventTime { get; set; }
        public bool IsLive { get; set; }
    }

    /// <summary>
    /// Multi-game bet structure supporting different bet types
    /// </summary>
    public class MultiGameBet
    {
        public Guid BetId { get; set; }
        public BetType Type { get; set; }
        public List<GameSelection> Games { get; set; } = new();
        public decimal TotalStake { get; set; }
        public decimal CalculatedOdds { get; set; }
        public decimal PotentialWinnings { get; set; }
        public decimal TotalLiability { get; set; }
        public DateTime PlacedAt { get; set; }

        public MultiGameBet()
        {
            BetId = Guid.NewGuid();
            PlacedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Bet calculation strategy based on bet type
    /// </summary>
    public interface IBetCalculationStrategy
    {
        /// <summary>
        /// Calculate combined odds for multiple games
        /// </summary>
        decimal CalculateCombinedOdds(List<GameSelection> games);

        /// <summary>
        /// Calculate total liability across all games
        /// </summary>
        decimal CalculateTotalLiability(List<GameSelection> games, decimal stake);

        /// <summary>
        /// Validate if all games can be combined
        /// </summary>
        ValidationResult ValidateCombination(List<GameSelection> games);
    }

    /// <summary>
    /// Single bet calculation strategy
    /// </summary>
    public class SingleBetCalculation : IBetCalculationStrategy
    {
        public decimal CalculateCombinedOdds(List<GameSelection> games)
        {
            if (games.Count != 1)
                throw new InvalidOperationException("Single bet must have exactly one game");
            return games[0].Odds;
        }

        public decimal CalculateTotalLiability(List<GameSelection> games, decimal stake)
        {
            if (games.Count != 1)
                throw new InvalidOperationException("Single bet must have exactly one game");
            return games[0].Rules.CalculateLiability(games[0].Odds, stake);
        }

        public ValidationResult ValidateCombination(List<GameSelection> games)
        {
            return games.Count == 1
                ? ValidationResult.Success()
                : ValidationResult.Failure("Single bet must contain exactly one game");
        }
    }

    /// <summary>
    /// Parlay bet calculation strategy - all must win
    /// </summary>
    public class ParlayBetCalculation : IBetCalculationStrategy
    {
        public decimal CalculateCombinedOdds(List<GameSelection> games)
        {
            if (games.Count < 2)
                throw new InvalidOperationException("Parlay must have at least 2 games");

            var combinedOdds = 1m;
            foreach (var game in games)
            {
                combinedOdds *= game.Odds;
            }
            return combinedOdds;
        }

        public decimal CalculateTotalLiability(List<GameSelection> games, decimal stake)
        {
            if (games.Count < 2)
                throw new InvalidOperationException("Parlay must have at least 2 games");

            var combinedOdds = CalculateCombinedOdds(games);

            // Liability is stake * (combined odds - 1)
            // But we need to account for each leg
            var totalLiability = 0m;
            var runningOdds = 1m;

            foreach (var game in games)
            {
                runningOdds *= game.Odds;
                totalLiability += stake * (runningOdds - 1) * 0.1m; // Spread across legs
            }

            return totalLiability;
        }

        public ValidationResult ValidateCombination(List<GameSelection> games)
        {
            var errors = new List<string>();

            if (games.Count < 2)
                errors.Add("Parlay must have at least 2 games");

            // Check if any two games are from same event (not allowed)
            var eventGrouping = games.GroupBy(g => g.GameId).Where(g => g.Count() > 1);
            if (eventGrouping.Any())
                errors.Add("Cannot parlay multiple selections from the same game");

            return errors.Any()
                ? ValidationResult.Failure("Parlay validation failed", errors.ToArray())
                : ValidationResult.Success();
        }
    }

    /// <summary>
    /// Teaser bet calculation strategy - adjusted spread
    /// </summary>
    public class TeaserBetCalculation : IBetCalculationStrategy
    {
        private const int TEASER_POINTS = 6; // 6-point teaser (NFL/NBA standard)

        public decimal CalculateCombinedOdds(List<GameSelection> games)
        {
            if (games.Count < 2)
                throw new InvalidOperationException("Teaser must have at least 2 games");

            // Teaser odds are typically fixed (e.g., -110)
            // Using standard teaser reduction formula

            var combinedOdds = 1m;
            foreach (var game in games)
            {
                // Reduced odds due to teaser adjustment
                var adjustedOdds = game.Odds - (decimal)(TEASER_POINTS * 0.02); // 2% per point
                combinedOdds *= adjustedOdds;
            }

            return combinedOdds;
        }

        public decimal CalculateTotalLiability(List<GameSelection> games, decimal stake)
        {
            var combinedOdds = CalculateCombinedOdds(games);
            return stake * (combinedOdds - 1);
        }

        public ValidationResult ValidateCombination(List<GameSelection> games)
        {
            var errors = new List<string>();

            if (games.Count < 2)
                errors.Add("Teaser must have at least 2 games");

            if (games.Any(g => g.SelectionType != "Spread" && g.SelectionType != "Total"))
                errors.Add("Teaser can only be used with Spread or Total selections");

            return errors.Any()
                ? ValidationResult.Failure("Teaser validation failed", errors.ToArray())
                : ValidationResult.Success();
        }
    }
}
