using System;
using System.Collections.Generic;

namespace BettingSystem.Domain.Sports
{
    /// <summary>
    /// Enumeration of supported sports
    /// </summary>
    public enum SportType
    {
        Football,
        Basketball,
        Tennis,
        HorseRacing,
        Cricket,
        Baseball
    }

    /// <summary>
    /// Base interface for sport-specific rules and calculations
    /// </summary>
    public interface ISportRules
    {
        SportType Sport { get; }

        /// <summary>
        /// Validate if bet parameters are valid for this sport
        /// </summary>
        ValidationResult ValidateBet(decimal odds, decimal stake, string selectionType);

        /// <summary>
        /// Calculate potential winnings based on sport rules
        /// </summary>
        decimal CalculateWinnings(decimal odds, decimal stake);

        /// <summary>
        /// Calculate liability impact for sportsbook
        /// </summary>
        decimal CalculateLiability(decimal odds, decimal stake);

        /// <summary>
        /// Check if odds are within acceptable range for this sport
        /// </summary>
        bool IsOddsValid(decimal odds);

        /// <summary>
        /// Get minimum and maximum stake limits
        /// </summary>
        (decimal Min, decimal Max) GetStakeLimits();

        /// <summary>
        /// Get supported selection types for this sport
        /// </summary>
        List<string> GetSupportedSelectionTypes();

        /// <summary>
        /// Calculate juice/vigorish for this sport
        /// </summary>
        decimal GetVig();
    }

    /// <summary>
    /// Validation result for bet validation
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new();

        public static ValidationResult Success()
        {
            return new ValidationResult { IsValid = true };
        }

        public static ValidationResult Failure(string message, params string[] errors)
        {
            return new ValidationResult
            {
                IsValid = false,
                Message = message,
                Errors = new List<string>(errors)
            };
        }
    }

    /// <summary>
    /// Market data for a sport event
    /// </summary>
    public class SportMarketData
    {
        public Guid MarketId { get; set; }
        public SportType Sport { get; set; }
        public string EventName { get; set; } = string.Empty;
        public DateTime EventTime { get; set; }
        public Dictionary<string, decimal> Odds { get; set; } = new();
        public bool IsLive { get; set; }
        public bool IsSuspended { get; set; }
    }
}
