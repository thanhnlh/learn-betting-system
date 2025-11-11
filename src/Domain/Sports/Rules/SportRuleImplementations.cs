using System;
using System.Collections.Generic;
using System.Linq;

namespace BettingSystem.Domain.Sports.Rules
{
    /// <summary>
    /// Football betting rules (Soccer)
    /// </summary>
    public class FootballRules : ISportRules
    {
        public SportType Sport => SportType.Football;
        private const decimal MIN_ODDS = 1.01m;
        private const decimal MAX_ODDS = 500m;
        private const decimal MIN_STAKE = 1m;
        private const decimal MAX_STAKE = 100000m;
        private const decimal VIG = 0.05m; // 5% vigorish

        public ValidationResult ValidateBet(decimal odds, decimal stake, string selectionType)
        {
            var errors = new List<string>();

            if (!IsOddsValid(odds))
                errors.Add($"Odds {odds} outside valid range ({MIN_ODDS}-{MAX_ODDS})");

            var (minStake, maxStake) = GetStakeLimits();
            if (stake < minStake || stake > maxStake)
                errors.Add($"Stake must be between {minStake} and {maxStake}");

            var supportedTypes = GetSupportedSelectionTypes();
            if (!supportedTypes.Contains(selectionType))
                errors.Add($"Unsupported selection type: {selectionType}. Supported: {string.Join(", ", supportedTypes)}");

            return errors.Any()
                ? ValidationResult.Failure("Football bet validation failed", errors.ToArray())
                : ValidationResult.Success();
        }

        public decimal CalculateWinnings(decimal odds, decimal stake)
        {
            // Standard calculation: Stake * Odds
            return stake * odds;
        }

        public decimal CalculateLiability(decimal odds, decimal stake)
        {
            // Liability = Stake * (Odds - 1)
            // This is what sportsbook owes if bet wins
            return stake * (odds - 1);
        }

        public bool IsOddsValid(decimal odds)
        {
            return odds >= MIN_ODDS && odds <= MAX_ODDS;
        }

        public (decimal Min, decimal Max) GetStakeLimits()
        {
            return (MIN_STAKE, MAX_STAKE);
        }

        public List<string> GetSupportedSelectionTypes()
        {
            return new List<string>
            {
                "HomeWin",
                "AwayWin",
                "Draw",
                "Over2.5",
                "Under2.5",
                "BothTeamsToScore",
                "DoubleChance",
                "Correct Score"
            };
        }

        public decimal GetVig()
        {
            return VIG;
        }
    }

    /// <summary>
    /// Basketball betting rules (NBA, EuroLeague, etc.)
    /// </summary>
    public class BasketballRules : ISportRules
    {
        public SportType Sport => SportType.Basketball;
        private const decimal MIN_ODDS = 1.01m;
        private const decimal MAX_ODDS = 300m;
        private const decimal MIN_STAKE = 5m;
        private const decimal MAX_STAKE = 50000m;
        private const decimal VIG = 0.04m; // 4% vigorish (slightly lower)

        public ValidationResult ValidateBet(decimal odds, decimal stake, string selectionType)
        {
            var errors = new List<string>();

            if (!IsOddsValid(odds))
                errors.Add($"Odds {odds} outside valid range ({MIN_ODDS}-{MAX_ODDS})");

            var (minStake, maxStake) = GetStakeLimits();
            if (stake < minStake || stake > maxStake)
                errors.Add($"Stake must be between {minStake} and {maxStake}");

            var supportedTypes = GetSupportedSelectionTypes();
            if (!supportedTypes.Contains(selectionType))
                errors.Add($"Unsupported selection type: {selectionType}");

            // Basketball specific: ensure spread is within ±20 points
            if (selectionType == "Spread" && !IsValidSpread(odds))
                errors.Add("Spread value must represent points difference");

            return errors.Any()
                ? ValidationResult.Failure("Basketball bet validation failed", errors.ToArray())
                : ValidationResult.Success();
        }

        public decimal CalculateWinnings(decimal odds, decimal stake)
        {
            return stake * odds;
        }

        public decimal CalculateLiability(decimal odds, decimal stake)
        {
            return stake * (odds - 1);
        }

        public bool IsOddsValid(decimal odds)
        {
            return odds >= MIN_ODDS && odds <= MAX_ODDS;
        }

        public (decimal Min, decimal Max) GetStakeLimits()
        {
            return (MIN_STAKE, MAX_STAKE);
        }

        public List<string> GetSupportedSelectionTypes()
        {
            return new List<string>
            {
                "MoneyLine",
                "Spread",
                "TotalPoints",
                "QuarterBets",
                "PlayerProps",
                "TeamProps"
            };
        }

        public decimal GetVig()
        {
            return VIG;
        }

        private bool IsValidSpread(decimal odds)
        {
            // Spread odds typically range from -110 to -140 in US format
            return odds >= -200 && odds <= 100;
        }
    }

    /// <summary>
    /// Tennis betting rules
    /// </summary>
    public class TennisRules : ISportRules
    {
        public SportType Sport => SportType.Tennis;
        private const decimal MIN_ODDS = 1.01m;
        private const decimal MAX_ODDS = 1000m; // Very high odds possible in tennis
        private const decimal MIN_STAKE = 2m;
        private const decimal MAX_STAKE = 25000m;
        private const decimal VIG = 0.06m; // 6% vigorish

        public ValidationResult ValidateBet(decimal odds, decimal stake, string selectionType)
        {
            var errors = new List<string>();

            if (!IsOddsValid(odds))
                errors.Add($"Odds {odds} outside valid range");

            var (minStake, maxStake) = GetStakeLimits();
            if (stake < minStake || stake > maxStake)
                errors.Add($"Stake must be between {minStake} and {maxStake}");

            var supportedTypes = GetSupportedSelectionTypes();
            if (!supportedTypes.Contains(selectionType))
                errors.Add($"Unsupported selection type: {selectionType}");

            return errors.Any()
                ? ValidationResult.Failure("Tennis bet validation failed", errors.ToArray())
                : ValidationResult.Success();
        }

        public decimal CalculateWinnings(decimal odds, decimal stake)
        {
            return stake * odds;
        }

        public decimal CalculateLiability(decimal odds, decimal stake)
        {
            return stake * (odds - 1);
        }

        public bool IsOddsValid(decimal odds)
        {
            return odds >= MIN_ODDS && odds <= MAX_ODDS;
        }

        public (decimal Min, decimal Max) GetStakeLimits()
        {
            return (MIN_STAKE, MAX_STAKE);
        }

        public List<string> GetSupportedSelectionTypes()
        {
            return new List<string>
            {
                "Win",
                "SetBetting",
                "GameBetting",
                "Tiebreak",
                "PlayerProps"
            };
        }

        public decimal GetVig()
        {
            return VIG;
        }
    }

    /// <summary>
    /// Horse Racing betting rules
    /// </summary>
    public class HorseRacingRules : ISportRules
    {
        public SportType Sport => SportType.HorseRacing;
        private const decimal MIN_ODDS = 1.01m;
        private const decimal MAX_ODDS = 2000m; // Very high odds for outsiders
        private const decimal MIN_STAKE = 0.5m;  // Pennies allowed
        private const decimal MAX_STAKE = 100000m;
        private const decimal VIG = 0.08m; // 8% vigorish (pari-mutuel style)

        public ValidationResult ValidateBet(decimal odds, decimal stake, string selectionType)
        {
            var errors = new List<string>();

            if (!IsOddsValid(odds))
                errors.Add($"Odds {odds} outside valid range");

            var (minStake, maxStake) = GetStakeLimits();
            if (stake < minStake || stake > maxStake)
                errors.Add($"Stake must be between {minStake} and {maxStake}");

            var supportedTypes = GetSupportedSelectionTypes();
            if (!supportedTypes.Contains(selectionType))
                errors.Add($"Unsupported selection type: {selectionType}");

            // Horse racing specific: check if odds represent valid fractional format
            if (selectionType == "Win" || selectionType == "Place" || selectionType == "Show")
            {
                if (!IsFractionalOddsValid(odds))
                    errors.Add("Invalid fractional odds format for horse racing");
            }

            return errors.Any()
                ? ValidationResult.Failure("Horse racing bet validation failed", errors.ToArray())
                : ValidationResult.Success();
        }

        public decimal CalculateWinnings(decimal odds, decimal stake)
        {
            return stake * odds;
        }

        public decimal CalculateLiability(decimal odds, decimal stake)
        {
            // Horse racing uses pari-mutuel, liability calculated differently
            return stake * (odds - 1) * 0.9m; // Adjusted for track takeout
        }

        public bool IsOddsValid(decimal odds)
        {
            return odds >= MIN_ODDS && odds <= MAX_ODDS;
        }

        public (decimal Min, decimal Max) GetStakeLimits()
        {
            return (MIN_STAKE, MAX_STAKE);
        }

        public List<string> GetSupportedSelectionTypes()
        {
            return new List<string>
            {
                "Win",
                "Place",
                "Show",
                "Exacta",
                "Trifecta",
                "Superfecta",
                "Daily Double"
            };
        }

        public decimal GetVig()
        {
            return VIG;
        }

        private bool IsFractionalOddsValid(decimal odds)
        {
            // Fractional odds should be in valid ranges
            return odds >= 0.1m && odds <= 2000m;
        }
    }
}
