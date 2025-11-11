# Event-Driven Betting System Architecture

## Overview

This project demonstrates a complete **Event-Driven Architecture** implementing:
- **Event Sourcing** - All state changes stored as immutable events
- **CQRS** - Command Query Responsibility Segregation
- **Kafka Integration** - Event publishing to distributed topics
- **Domain-Driven Design** - Clear bounded contexts

## Architecture Layers

### 1. Domain Layer (`src/Domain/`)

#### Core Aggregates

**Account Aggregate**
- Manages player accounts and balances
- Events: `AccountCreatedEvent`, `FundsDepositedEvent`, `FundsWithdrawnEvent`

**Sportsbook Aggregate**
- Manages betting operations and liability tracking
- Events: `SportbookCreatedEvent`, `BetPlacedEvent`, `BetSettledEvent`, `SportbookLiabilityUpdatedEvent`
- Tracks active bets and total liability exposure

**OddsMarket Aggregate**
- Manages real-time odds for specific events
- Events: `OddsMarketCreatedEvent`, `OddsUpdatedEvent`, `MarketSuspendedEvent`, `MarketActivatedEvent`
- Tracks market state, odds changes, and volume

### 2. Application Layer (`src/Application/`)

#### CQRS Pattern Implementation

**Commands** (Write Operations)
```
CreateAccountCommand
DepositFundsCommand
WithdrawFundsCommand
CreateSportbookCommand
PlaceBetCommand
CreateOddsMarketCommand
UpdateOddsCommand
SuspendMarketCommand
```

**Queries** (Read Operations)
```
GetAccountBalanceQuery
GetAccountDetailsQuery
```

**Mediator Pattern**
- Routes commands to handlers
- Routes queries to handlers
- Separates request from processing

### 3. Infrastructure Layer (`src/Infrastructure/`)

#### Messaging & Event Publishing

**Event Publishing**
```csharp
IEventPublisher - Interface for publishing events
IEventSubscriber - Interface for subscribing to events
InMemoryEventPublisher - Test implementation
InMemoryEventSubscriber - Test implementation
```

**Kafka Topics Configuration**
```
account-events          // Account domain events
sportsbook-events       // Sportsbook operations
odds-updates           // Real-time odds changes
bet-placed            // New bets placed
bet-settled           // Bets settled
liability-updates     // Liability tracking updates
```

## Event Flow

### Bet Placement Flow

```
User Request
    ↓
PlaceBetCommand (CQRS)
    ↓
PlaceBetCommandHandler
    ↓
Sportsbook.PlaceBet() (Domain Logic)
    ↓
Raises: BetPlacedEvent + SportbookLiabilityUpdatedEvent
    ↓
EventStore.AppendEventAsync() (Persistence)
    ↓
EventPublisher.PublishAsync() (Kafka Topics)
    │
    ├─→ bet-placed topic
    └─→ liability-updates topic
    ↓
Event Subscribers Notified
    ↓
Downstream Systems Process Events
```

### Odds Update Flow

```
Odds Change Detected
    ↓
UpdateOddsCommand
    ↓
UpdateOddsCommandHandler
    ↓
OddsMarket.UpdateOdds() (Domain Logic)
    ↓
Raises: OddsUpdatedEvent
    ↓
EventStore.AppendEventAsync() (Persistence)
    ↓
EventPublisher.PublishAsync() → odds-updates topic (Kafka)
    ↓
Real-time Subscribers Updated
    ├─→ UI Dashboard
    ├─→ Risk Management System
    └─→ Analytics Pipeline
```

## State Reconstruction Example

### Scenario: Query Sportsbook Liability

```
Query: GetSportbookState(sportbookId)
    ↓
EventStore.GetEventsAsync(sportbookId)
    ↓
Returns: [
    SportbookCreatedEvent(TotalLiability = 0),
    BetPlacedEvent(Stake: $500, Odds: 1.65) → Liability += $325,
    BetPlacedEvent(Stake: $300, Odds: 2.40) → Liability += $420,
    BetSettledEvent(Win) → Liability -= $100,
    ...
]
    ↓
Replay Events to Reconstruct State
    ↓
Final State:
    {
      SportbookId: guid,
      Name: "BetKing",
      TotalLiability: $645,
      ActiveBets: 15
    }
```

## Key Features

### 1. Complete Audit Trail
Every state change is persisted as an event
```
Timestamp | Event Type | Details | Version
2025-11-09 10:00:00 | AccountCreated | Balance: $5000 | 1
2025-11-09 10:00:05 | BetPlaced | Stake: $500 | 2
2025-11-09 10:00:10 | BetPlaced | Stake: $300 | 3
```

### 2. Real-time Liability Tracking
```csharp
Bet Amount: $500
Odds: 1.65
Liability = $500 × (1.65 - 1) = $325

If bet wins: Sportsbook pays $500 × 1.65 = $825
If bet loses: Sportsbook keeps $500
```

### 3. Distributed Event Processing
```
Kafka Topics
├─ account-events (consumed by: accounting system)
├─ sportsbook-events (consumed by: compliance)
├─ odds-updates (consumed by: trading, risk management)
├─ bet-placed (consumed by: promotions, analytics)
├─ bet-settled (consumed by: settlement, reporting)
└─ liability-updates (consumed by: risk management)
```

## Running the Demo

```powershell
cd d:\projects\learn-betting-system\src
dotnet run --project EventDrivenDemo.cs
```

### Demo Output

The extended demo performs:

1. **PHASE 1: Setup** - Create player account with $5,000 balance
2. **PHASE 2: Create Sportsbook** - Create "BetKing" sportsbook
3. **PHASE 3: Create Market** - Create odds market for football match
4. **PHASE 4: Update Odds** - Real-time odds movement
5. **PHASE 5: Place Bets** - Player places two bets
6. **PHASE 6: Suspend Market** - Market closes for in-play betting
7. **PHASE 7: Query State** - Display current account state
8. **PHASE 8: Event History** - Show complete audit trail
9. **Kafka Event Log** - Display published events by topic

## Project Structure

```
src/
├── Domain/
│   ├── Events/
│   │   ├── DomainEvent.cs
│   │   └── EventStore.cs
│   ├── Aggregates/
│   │   ├── Account.cs
│   │   ├── AccountEvents.cs
│   │   ├── Sportsbooks/
│   │   │   ├── Sportsbook.cs
│   │   │   └── SportbookEvents.cs
│   │   └── OddsEngine/
│   │       ├── OddsMarket.cs
│   │       └── OddsEngineEvents.cs
│   └── AggregateRoot.cs
├── Application/
│   ├── CQRS/
│   │   ├── Commands.cs
│   │   ├── Queries.cs
│   │   └── Mediator.cs
│   ├── Commands/
│   │   ├── AccountCommands.cs
│   │   ├── AccountCommandHandlers.cs
│   │   ├── SportbookAndOddsCommands.cs
│   │   └── SportbookAndOddsCommandHandlers.cs
│   └── Queries/
│       ├── AccountQueries.cs
│       └── AccountQueryHandlers.cs
├── Infrastructure/
│   └── Messaging/
│       ├── EventPublishing.cs
│       └── KafkaConfiguration.cs
└── API/
    ├── Program.cs (basic demo)
    └── EventDrivenDemo.cs (extended demo)
```

## Event Publishing to Kafka (Production)

Replace `InMemoryEventPublisher` with real Kafka:

```csharp
// Using Confluent.Kafka
public class KafkaEventPublisher : IEventPublisher
{
    private readonly IProducer<string, string> _producer;

    public async Task PublishAsync<TEvent>(TEvent @event, string topic) where TEvent : DomainEvent
    {
        var message = new Message<string, string>
        {
            Key = @event.EventId.ToString(),
            Value = EventSerializer.SerializeEvent(@event)
        };

        await _producer.ProduceAsync(topic, message);
    }
}
```

## Design Patterns Used

1. **Event Sourcing** - Complete event history for reconstruction
2. **CQRS** - Separated read and write models
3. **Aggregate Pattern** - Transactional consistency boundaries
4. **Mediator Pattern** - Request routing and decoupling
5. **Domain Events** - Cross-aggregate communication
6. **Event Publishing** - Asynchronous event distribution

## Benefits of This Architecture

✅ **Scalability**
- Separated read/write concerns
- Horizontal scaling of event consumers
- Independent sportsbook operations

✅ **Reliability**
- Complete audit trail
- Event replay for recovery
- Idempotent event processing

✅ **Flexibility**
- New consumers can subscribe to events
- Easy to add new business logic
- Loosely coupled components

✅ **Debugging**
- Complete event history
- Time-travel reconstruction
- Clear event causality

## Next Steps

1. **Replace In-Memory Store** → EventStoreDB or SQL Server
2. **Add Kafka Integration** → Confluent.Kafka NuGet
3. **Implement Web API** → ASP.NET Core controllers
4. **Add Projections** → Read model updates
5. **Setup Monitoring** → Event metrics and logging
6. **Add Sagas** → Multi-step orchestration

## References

- [Event Sourcing Pattern](https://martinfowler.com/eaaDev/EventSourcing.html)
- [CQRS Pattern](https://martinfowler.com/bliki/CQRS.html)
- [Domain-Driven Design](https://www.domainlanguage.com/ddd/)
- [Kafka Architecture](https://kafka.apache.org/documentation/)
