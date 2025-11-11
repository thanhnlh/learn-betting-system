using System;
using System.Collections.Concurrent;

namespace BettingSystem.Infrastructure.RateLimiting
{
    /// <summary>
    /// Token Bucket Algorithm for rate limiting.
    ///
    /// How it works:
    /// - Tokens are added at a constant rate (refill rate)
    /// - Each operation consumes a token
    /// - If no tokens available, request is rejected
    /// - Maximum capacity is the bucket size
    /// - Burst operations are allowed up to bucket size
    ///
    /// Use cases:
    /// - Rate limit bet placements
    /// - Prevent API abuse
    /// - Control resource usage
    /// </summary>
    public interface ITokenBucket
    {
        bool TryConsumeToken(int tokensRequired = 1);
        int AvailableTokens { get; }
        void Reset();
    }

    public class TokenBucket : ITokenBucket
    {
        private readonly int _capacity;
        private readonly double _refillRate; // tokens per second
        private double _tokens;
        private DateTime _lastRefillTime;
        private readonly object _lock = new();

        /// <summary>
        /// Create a Token Bucket
        /// </summary>
        /// <param name="capacity">Maximum tokens in bucket</param>
        /// <param name="refillRate">Tokens to add per second</param>
        public TokenBucket(int capacity, double refillRate)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be positive");
            if (refillRate <= 0)
                throw new ArgumentException("Refill rate must be positive");

            _capacity = capacity;
            _refillRate = refillRate;
            _tokens = capacity; // Start with full bucket
            _lastRefillTime = DateTime.UtcNow;
        }

        public bool TryConsumeToken(int tokensRequired = 1)
        {
            if (tokensRequired <= 0)
                throw new ArgumentException("Tokens required must be positive");

            lock (_lock)
            {
                RefillTokens();

                if (_tokens >= tokensRequired)
                {
                    _tokens -= tokensRequired;
                    return true;
                }

                return false;
            }
        }

        public int AvailableTokens
        {
            get
            {
                lock (_lock)
                {
                    RefillTokens();
                    return (int)_tokens;
                }
            }
        }

        public void Reset()
        {
            lock (_lock)
            {
                _tokens = _capacity;
                _lastRefillTime = DateTime.UtcNow;
            }
        }

        private void RefillTokens()
        {
            var now = DateTime.UtcNow;
            var elapsed = (now - _lastRefillTime).TotalSeconds;

            // Add tokens based on time elapsed and refill rate
            var tokensToAdd = elapsed * _refillRate;
            _tokens = Math.Min(_capacity, _tokens + tokensToAdd);

            _lastRefillTime = now;
        }
    }

    /// <summary>
    /// Multi-user Token Bucket Manager
    /// Manages separate buckets for different users
    /// </summary>
    public interface ITokenBucketManager
    {
        bool TryConsumeToken(Guid userId, int tokensRequired = 1);
        int GetAvailableTokens(Guid userId);
        void ResetUserBucket(Guid userId);
        void InitializeUserBucket(Guid userId, int capacity, double refillRate);
    }

    public class TokenBucketManager : ITokenBucketManager
    {
        private readonly ConcurrentDictionary<Guid, ITokenBucket> _userBuckets = new();
        private readonly int _defaultCapacity;
        private readonly double _defaultRefillRate;

        /// <summary>
        /// Initialize the manager with default settings
        /// </summary>
        /// <param name="defaultCapacity">Default bucket capacity per user</param>
        /// <param name="defaultRefillRate">Default refill rate (tokens/second)</param>
        public TokenBucketManager(int defaultCapacity = 100, double defaultRefillRate = 10.0)
        {
            _defaultCapacity = defaultCapacity;
            _defaultRefillRate = defaultRefillRate;
        }

        public bool TryConsumeToken(Guid userId, int tokensRequired = 1)
        {
            var bucket = GetOrCreateBucket(userId);
            return bucket.TryConsumeToken(tokensRequired);
        }

        public int GetAvailableTokens(Guid userId)
        {
            var bucket = GetOrCreateBucket(userId);
            return bucket.AvailableTokens;
        }

        public void ResetUserBucket(Guid userId)
        {
            if (_userBuckets.TryGetValue(userId, out var bucket))
            {
                bucket.Reset();
            }
        }

        public void InitializeUserBucket(Guid userId, int capacity, double refillRate)
        {
            var bucket = new TokenBucket(capacity, refillRate);
            _userBuckets[userId] = bucket;
        }

        private ITokenBucket GetOrCreateBucket(Guid userId)
        {
            return _userBuckets.GetOrAdd(userId, _ =>
                new TokenBucket(_defaultCapacity, _defaultRefillRate));
        }
    }

    /// <summary>
    /// Rate limiting configuration for bet basket operations
    /// </summary>
    public class BetBasketRateLimitConfig
    {
        /// <summary>Maximum bets allowed per time window</summary>
        public int MaxBetsPerWindow { get; set; } = 100;

        /// <summary>Tokens added per second (controls burst size)</summary>
        public double TokenRefillRate { get; set; } = 10.0; // 10 bets per second

        /// <summary>Cost in tokens for different operations</summary>
        public int AddBetTokenCost { get; set; } = 1;
        public int RemoveBetTokenCost { get; set; } = 1;
        public int PlaceBasketTokenCost { get; set; } = 5; // Placing entire basket is more expensive

        public override string ToString()
        {
            return $"BetBasketRateLimitConfig: Max={MaxBetsPerWindow}, RefillRate={TokenRefillRate}/s, " +
                   $"AddCost={AddBetTokenCost}, RemoveCost={RemoveBetTokenCost}, PlaceCost={PlaceBasketTokenCost}";
        }
    }
}
