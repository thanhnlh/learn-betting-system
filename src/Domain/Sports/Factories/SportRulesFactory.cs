using System;
using System.Collections.Generic;
using BettingSystem.Domain.Sports.Rules;

namespace BettingSystem.Domain.Sports.Factories
{
    /// <summary>
    /// Factory interface for creating sport-specific rules
    /// </summary>
    public interface ISportRulesFactory
    {
        /// <summary>
        /// Create rules for a specific sport type
        /// </summary>
        ISportRules CreateRules(SportType sportType);

        /// <summary>
        /// Check if sport type is supported
        /// </summary>
        bool IsSupported(SportType sportType);

        /// <summary>
        /// Get all supported sports
        /// </summary>
        List<SportType> GetSupportedSports();
    }

    /// <summary>
    /// Concrete factory implementation for sport rules
    /// </summary>
    public class SportRulesFactory : ISportRulesFactory
    {
        private readonly Dictionary<SportType, ISportRules> _rulesCache = new();

        public SportRulesFactory()
        {
            // Initialize rules instances
            _rulesCache[SportType.Football] = new FootballRules();
            _rulesCache[SportType.Basketball] = new BasketballRules();
            _rulesCache[SportType.Tennis] = new TennisRules();
            _rulesCache[SportType.HorseRacing] = new HorseRacingRules();
        }

        public ISportRules CreateRules(SportType sportType)
        {
            if (!_rulesCache.TryGetValue(sportType, out var rules))
            {
                throw new NotSupportedException($"Sport type '{sportType}' is not supported. Supported sports: {string.Join(", ", GetSupportedSports())}");
            }

            return rules;
        }

        public bool IsSupported(SportType sportType)
        {
            return _rulesCache.ContainsKey(sportType);
        }

        public List<SportType> GetSupportedSports()
        {
            return new List<SportType>(_rulesCache.Keys);
        }
    }

    /// <summary>
    /// Extension method for easy factory creation
    /// </summary>
    public static class SportRulesFactoryExtensions
    {
        public static ISportRulesFactory CreateDefault()
        {
            return new SportRulesFactory();
        }
    }
}
