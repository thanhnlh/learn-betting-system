# Bet Basket - Shopping Cart with Token Bucket Rate Limiting

## Overview

The Bet Basket is a shopping cart system for sports betting that allows players to accumulate multiple bets before submission. It incorporates the **Token Bucket algorithm** for sophisticated rate limiting to:

- Prevent API abuse
- Control betting volume
- Ensure fair resource allocation
- Support burst traffic while maintaining average rate limits

## Architecture

### 1. Token Bucket Algorithm

The **Token Bucket** algorithm is a rate limiting technique that:

- **Tokens** are added to a bucket at a constant rate (refill rate)
- Each operation consumes one or more tokens
- If tokens are available, the operation is allowed
- If no tokens available, the operation is rejected/delayed
- Bucket has a maximum capacity (prevents unlimited accumulation)

#### Token Bucket Benefits

✅ **Burst Support** - Allows sudden spikes in traffic
✅ **Fair Allocation** - Average rate remains controlled
✅ **Per-User Limiting** - Each user gets their own bucket
✅ **Configurable Costs** - Different operations use different token amounts

### 2. Bet Basket Domain Model

```
BetBasketAggregate
├── Id (Basket ID)
├── AccountId (Player)
├── Items (BetItem[])
│   ├── BetId
│   ├── EventKey (RACE_001, MATCH_001)
│   ├── Selection (Horse_1, Home)
│   ├── Odds (1.50, 2.00)
│   ├── StakeAmount ($100)
│   └── BetType (Win, Place, Exacta)
├── CreatedAt
├── SubmittedAt
└── IsSubmitted
```

### 3. Event-Driven Basket Operations

```
BetBasketCreatedEvent
    ↓
BetAddedToBasketEvent (1+ times, each consumes 1 token)
    ↓
BetRemovedFromBasketEvent (0+ times, each consumes 1 token)
    ↓
BasketClearedEvent (optional)
    ↓
BasketSubmittedEvent (consumes 5 tokens)
```

## Token Bucket Configuration

```csharp
BetBasketRateLimitConfig config = new()
{
    MaxBetsPerWindow = 100,              // Bucket capacity
    TokenRefillRate = 10.0,              // Tokens added per second
    AddBetTokenCost = 1,                 // Cost to add a bet
    RemoveBetTokenCost = 1,              // Cost to remove a bet
    PlaceBasketTokenCost = 5             // Cost to submit basket
};
```

### Rate Limiting Scenarios

**Scenario 1: Normal Usage**
```
Time: 0.0s
├─ Bucket: [████████████████████████] (50 tokens)
├─ Add Bet 1 (costs 1 token) → 49 tokens
├─ Add Bet 2 (costs 1 token) → 48 tokens
└─ Add Bet 3 (costs 1 token) → 47 tokens

Time: 1.0s
├─ Refill: +5 tokens
└─ Bucket: [████████████████████████] (52 tokens)
```

**Scenario 2: Rapid Bet Addition (Burst)**
```
Time: 0.0s
├─ Bucket: [████████████████████████] (50 tokens)
├─ Add Bet 1 (costs 1 token) → 49 tokens
├─ Add Bet 2 (costs 1 token) → 48 tokens
├─ ... add 48 more bets ...
└─ Add Bet 50 (costs 1 token) → 0 tokens

Time: 0.1s
├─ Try Add Bet 51: REJECTED
│  "Rate limit exceeded. Required: 1 token, Available: 0"
└─ Bucket: [░░░░░░░░░░░░░░░░░░░░░░░░░░] (0 tokens)

Time: 0.2s
├─ Refill: +1 token (5 tokens/sec × 0.1s)
└─ Bucket: [█░░░░░░░░░░░░░░░░░░░░░░░░░] (1 token)

Time: 0.4s
├─ Refill: +2 tokens
└─ Add Bet 51 now allowed
```

**Scenario 3: Submit After Rate Limiting**
```
After adding 15 bets:
├─ Tokens remaining: 35
├─ Try to submit (costs 5 tokens): SUCCESS
├─ Tokens remaining: 30
└─ Basket status: SUBMITTED
```

## CQRS Operations with Rate Limiting

### Commands

| Command | Token Cost | Description |
|---------|-----------|-------------|
| `CreateBetBasketCommand` | 0 | Create new basket |
| `AddBetToBasketCommand` | 1 | Add single bet |
| `RemoveBetFromBasketCommand` | 1 | Remove single bet |
| `ClearBasketCommand` | 0 | Clear all bets |
| `SubmitBasketCommand` | 5 | Submit entire basket |

### Query Capabilities

- Get basket state (count, total stake, potential return)
- Check available tokens
- Retrieve event history

## Event Flow Example

```
1. Player creates basket
   BetBasketCreatedEvent

2. Add 15 bets (consuming 15 tokens, each checking rate limit)
   BetAddedToBasketEvent (×15)

3. Remove 1 bet (consuming 1 token)
   BetRemovedFromBasketEvent

4. Remove another bet
   BetRemovedFromBasketEvent

5. Submit basket (consuming 5 tokens)
   BasketSubmittedEvent

Events published to Kafka topics:
├─ bet-basket-created: [BetBasketCreatedEvent]
├─ bet-basket-updated: [BetAddedToBasketEvent ×15, BetRemovedFromBasketEvent ×2]
├─ bet-basket-submitted: [BasketSubmittedEvent]
└─ bet-basket-rate-limit: [Any rate limit exceeded events]
```

## Rate Limiting Implementation Details

### Token Calculation

```csharp
elapsedSeconds = (now - lastRefill).TotalSeconds
tokensToAdd = elapsedSeconds * refillRate
currentTokens = Math.Min(capacity, currentTokens + tokensToAdd)

// Example:
// Capacity: 100, RefillRate: 10/sec
// After 2 seconds: +20 tokens (if none used)
// Max stays at 100 (capped by capacity)
```

### Per-User Isolation

```csharp
ITokenBucketManager manager = new TokenBucketManager(capacity: 100, refillRate: 10);

// Each user gets independent bucket
bool allowed1 = manager.TryConsumeToken(userId1, cost: 1);  // Independent
bool allowed2 = manager.TryConsumeToken(userId2, cost: 1);  // Independent

// User1 rate limit doesn't affect User2
```

### Thread Safety

- Token buckets use locks for thread-safe operations
- Multiple threads can safely access same bucket
- Concurrent bet additions handled atomically

## Demo Output Analysis

The demo demonstrates:

### Phase 1: Account Setup
- Create player account with $10,000 balance

### Phase 2: Create Bet Basket
- Initialize shopping cart
- Display rate limit configuration

### Phase 3: Add Bets Rapidly
- Add 15 bets with 100ms delay between each
- Monitor token consumption
- Show decreasing available tokens
- All 15 bets added successfully (within capacity)

### Phase 4-5: Basket Operations
- Query basket state (count, total stake, returns)
- Remove a bet (demonstrate removal)
- Submit basket

### Phase 6-8: Event History & Analysis
- Show event breakdown
- Display Kafka topic publishing
- Analyze token bucket state
- Calculate refill metrics

## Practical Usage Patterns

### Pattern 1: Normal Betting Session
```csharp
// Create basket
var basketId = Guid.NewGuid();
await mediator.SendAsync(new CreateBetBasketCommand(basketId, accountId));

// Add bets gradually
for (int i = 0; i < 10; i++)
{
    await mediator.SendAsync(new AddBetToBasketCommand(
        basketId, Guid.NewGuid(), eventKey, selection, odds, stake, "Win"
    ));
    await Task.Delay(500); // Rate limited naturally
}

// Submit when ready
await mediator.SendAsync(new SubmitBasketCommand(basketId, accountId));
```

### Pattern 2: Burst Protection
```csharp
// Try to add many bets rapidly
int addedCount = 0;
for (int i = 0; i < 100; i++)
{
    try
    {
        await mediator.SendAsync(new AddBetToBasketCommand(...));
        addedCount++;
    }
    catch (InvalidOperationException ex) when (ex.Message.Contains("Rate limit"))
    {
        // Rate limited - wait and retry
        await Task.Delay(1000); // Wait for token refill
        i--; // Retry this bet
    }
}
```

### Pattern 3: Monitoring Token State
```csharp
// Check before operation
int availableTokens = tokenBucketManager.GetAvailableTokens(basketId);

if (availableTokens >= 5) // Can submit (needs 5 tokens)
{
    await mediator.SendAsync(new SubmitBasketCommand(basketId, accountId));
}
else
{
    // Not enough tokens, wait or use cheaper operation
    Console.WriteLine($"Need to wait for token refill. Available: {availableTokens}");
}
```

## Configuration Tuning

### For High-Frequency Traders
```csharp
new BetBasketRateLimitConfig
{
    MaxBetsPerWindow = 200,
    TokenRefillRate = 50.0,     // 50 bets/second
    AddBetTokenCost = 1,
    RemoveBetTokenCost = 1,
    PlaceBasketTokenCost = 10   // Higher submission cost
};
```

### For Casual Players
```csharp
new BetBasketRateLimitConfig
{
    MaxBetsPerWindow = 20,
    TokenRefillRate = 1.0,      // 1 bet/second
    AddBetTokenCost = 1,
    RemoveBetTokenCost = 1,
    PlaceBasketTokenCost = 2
};
```

## Scaling Considerations

### Multi-User Environment
- Each user gets independent token bucket
- No cross-user impact
- Scales linearly with user count

### Distributed Systems
- Token bucket could be stored in distributed cache (Redis)
- Requires atomic operations
- Potential consistency considerations

### Cloud Deployment
```
API Gateway (Rate Limiting Layer)
    ↓
Load Balancer
    ↓
[Microservice 1] [Microservice 2] [Microservice 3]
    ↓              ↓                ↓
    Token Buckets (per user)
    ↓              ↓                ↓
Event Store
    ↓
Kafka Topics
```

## Testing the System

### Unit Tests
```csharp
[Test]
public void TokenBucket_ConsumesTokensCorrectly()
{
    var bucket = new TokenBucket(capacity: 10, refillRate: 1);
    Assert.IsTrue(bucket.TryConsumeToken(5));
    Assert.AreEqual(5, bucket.AvailableTokens);
}

[Test]
public void TokenBucket_RefillsOverTime()
{
    var bucket = new TokenBucket(capacity: 10, refillRate: 2);
    bucket.TryConsumeToken(5);
    Thread.Sleep(1000);
    Assert.IsTrue(bucket.AvailableTokens >= 7); // 5 + 2 seconds × 1 token/sec
}
```

### Integration Tests
```csharp
[Test]
public async Task BasketDemo_AddsMultipleBetsWithinLimit()
{
    // Create basket with rate limit of 10 tokens
    // Add 10 bets - should all succeed
    // Add 11th bet - should fail
}
```

## Summary

The Bet Basket system provides:

✅ **Shopping Cart Functionality** - Add/remove/submit bets
✅ **Token Bucket Rate Limiting** - Prevent abuse and control load
✅ **Event Sourcing** - Complete audit trail
✅ **CQRS Pattern** - Clean command/query separation
✅ **Per-User Isolation** - Fair resource allocation
✅ **Burst Support** - Handle sudden traffic spikes
✅ **Configurable** - Tune for different user types
✅ **Thread-Safe** - Safe for concurrent access

This implementation demonstrates production-ready rate limiting patterns suitable for high-traffic betting platforms.
