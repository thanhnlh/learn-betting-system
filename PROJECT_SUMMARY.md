# Event-Driven Betting System - Project Summary

## ✅ Project Successfully Built and Tested

This project demonstrates a complete **Event-Driven Architecture** with **Event Sourcing**, **CQRS**, and **Kafka Integration** for a betting system.

---

## 📊 What Was Built

### Phase 1: Account Management (PAM & Wallets)
- ✅ **Account Aggregate** - Player account management
- ✅ **Wallet Operations** - Deposit and withdrawal functionality
- ✅ **Event Sourcing** - Complete audit trail of all transactions

### Phase 2: Sportsbooks
- ✅ **Sportsbook Aggregate** - Betting operations management
- ✅ **Bet Placement** - Place and track bets
- ✅ **Liability Tracking** - Real-time sportsbook exposure calculation
- ✅ **Bet Settlement** - Record bet outcomes

### Phase 3: Odds Engine
- ✅ **OddsMarket Aggregate** - Real-time odds management
- ✅ **Odds Updates** - Track odds changes with volume information
- ✅ **Market Suspension** - Control market availability
- ✅ **Market Activation** - Reopen markets after suspension

### Phase 4: Event-Driven Architecture
- ✅ **Event Store** - In-memory event persistence
- ✅ **Event Publishing** - Kafka-style topic publishing
- ✅ **CQRS Pattern** - Separated commands and queries
- ✅ **Event Mediator** - Request routing and handling

---

## 🏗️ Architecture Layers

```
┌─────────────────────────────────────────────────────────────┐
│                     API Layer                               │
│  (Program.cs / EventDrivenDemo.cs)                          │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│              Application Layer (CQRS)                       │
│  ├─ Commands (PlaceBet, UpdateOdds, etc.)                 │
│  ├─ Command Handlers                                       │
│  ├─ Queries (GetBalance, GetDetails)                      │
│  └─ Query Handlers                                         │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│                    Domain Layer                             │
│  ├─ Account Aggregate                                       │
│  ├─ Sportsbook Aggregate                                    │
│  ├─ OddsMarket Aggregate                                    │
│  └─ Domain Events (AccountCreated, BetPlaced, etc.)        │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│              Infrastructure Layer                           │
│  ├─ Event Store (In-Memory / DB)                           │
│  ├─ Event Publisher (Kafka Topics)                         │
│  └─ Event Subscriber (Consumer Groups)                     │
└─────────────────────────────────────────────────────────────┘
```

---

## 🔄 Event Flow Example: Bet Placement

```
1. User places $500 bet on Home @ 1.65 odds
                ↓
2. PlaceBetCommand created
                ↓
3. PlaceBetCommandHandler processes command
                ↓
4. Sportsbook.PlaceBet() executes business logic
                ↓
5. Generates events:
   - BetPlacedEvent ($500, odds 1.65)
   - SportbookLiabilityUpdatedEvent (liability +$325)
                ↓
6. Events stored in Event Store
                ↓
7. Events published to Kafka topics:
   - bet-placed topic → receives BetPlacedEvent
   - liability-updates topic → receives SportbookLiabilityUpdatedEvent
                ↓
8. Downstream systems consume events:
   - Risk Management → updates exposure
   - Accounting → records transaction
   - Analytics → logs bet placement
   - UI Dashboard → updates display
```

---

## 📁 Project Structure

```
src/
├── Domain/                              # Core business logic
│   ├── Aggregates/
│   │   ├── Account.cs                  # Player account aggregate
│   │   ├── AccountEvents.cs            # Account events
│   │   ├── Sportsbooks/
│   │   │   ├── Sportsbook.cs          # Sportsbook aggregate
│   │   │   └── SportbookEvents.cs     # Sportsbook events
│   │   └── OddsEngine/
│   │       ├── OddsMarket.cs          # Odds market aggregate
│   │       └── OddsEngineEvents.cs    # Odds events
│   ├── Events/
│   │   ├── DomainEvent.cs             # Base event class
│   │   └── EventStore.cs              # Event storage interface
│   └── AggregateRoot.cs               # Base aggregate class
│
├── Application/                         # CQRS & Use Cases
│   ├── CQRS/
│   │   ├── Commands.cs                # Command interfaces
│   │   ├── Queries.cs                 # Query interfaces
│   │   └── Mediator.cs                # Mediator implementation
│   ├── Commands/
│   │   ├── AccountCommands.cs         # Account commands
│   │   ├── SportbookAndOddsCommands.cs# Sportsbook & Odds commands
│   │   ├── AccountCommandHandlers.cs  # Account handlers
│   │   └── SportbookAndOddsCommandHandlers.cs # Sportsbook handlers
│   └── Queries/
│       ├── AccountQueries.cs          # Query definitions
│       └── AccountQueryHandlers.cs    # Query handlers
│
├── Infrastructure/                      # Technical infrastructure
│   └── Messaging/
│       ├── EventPublishing.cs         # Event publisher/subscriber
│       └── KafkaConfiguration.cs      # Kafka topics config
│
└── API/
    ├── Program.cs                      # Basic demo (Account & Wallet)
    ├── EventDrivenDemo.cs             # Full event-driven demo
    └── Startup.cs                      # Demo configuration
```

---

## 🎯 Key Design Patterns Implemented

### 1. **Event Sourcing**
```csharp
// All state changes stored as events
var events = new List<DomainEvent> {
    new AccountCreatedEvent(...),
    new FundsDepositedEvent(...),
    new BetPlacedEvent(...),
    new SportbookLiabilityUpdatedEvent(...)
};

// Replay events to reconstruct state
foreach (var @event in events) {
    account.ApplyEvent(@event);
}
// Result: account state matches accumulated events
```

### 2. **CQRS (Command Query Responsibility Segregation)**
```
Write Path (Commands):
  User Action → Command → Handler → Domain Logic → Events → Store

Read Path (Queries):
  User Request → Query → Handler → Event Store → Reconstruct State → Return
```

### 3. **Aggregate Pattern**
```csharp
// Aggregate = Unit of consistency
// Each aggregate manages its own invariants

Account aggregate:
  - Ensures balance never goes negative
  - Manages account state atomically

Sportsbook aggregate:
  - Manages all bets for that sportsbook
  - Calculates liability
  - Enforces business rules

OddsMarket aggregate:
  - Manages odds for specific event
  - Controls market state (active/suspended)
```

### 4. **Mediator Pattern**
```csharp
// Decouple request senders from handlers
mediator.RegisterCommandHandler(new PlaceBetCommandHandler(...));
await mediator.SendAsync(new PlaceBetCommand(...));

// Mediator routes to appropriate handler
// Sender doesn't know about specific handler
```

---

## 🚀 Running the Application

### Build
```powershell
cd d:\projects\learn-betting-system\src
dotnet build
```

### Run Event-Driven Demo (Default)
```powershell
dotnet run
```

### Run Basic Demo (Optional)
Modify `BettingSystem.csproj` and set:
```xml
<StartupObject>BettingSystem.ConsoleApp.BasicDemo</StartupObject>
```

Then run:
```powershell
dotnet run
```

---

## 📊 Demo Output Analysis

The demo demonstrates:

**8 Phases of Event-Driven System:**
1. ✅ Account Setup - Player creates account with $5000
2. ✅ Sportsbook Creation - "BetKing" sportsbook initialized
3. ✅ Market Creation - Football match odds market created
4. ✅ Odds Updates - Real-time odds movement (1.50→1.65, 2.50→2.40)
5. ✅ Bet Placement - Two bets placed ($500 and $300)
6. ✅ Market Suspension - Market closed for in-play betting
7. ✅ State Queries - Current account state retrieved
8. ✅ Event History - Complete audit trail displayed

**Kafka Event Topics Published:**
- `sportsbook-events` - 1 event
- `odds-updates` - 4 events
- `bet-placed` - 2 events
- `liability-updates` - 2 events

**Total Events Generated:** 9 events stored and published

---

## 🔗 Event Publishing Topics

| Topic | Purpose | Events |
|-------|---------|--------|
| `account-events` | Account operations | AccountCreated, FundsDeposited, FundsWithdrawn |
| `sportsbook-events` | Sportsbook operations | SportbookCreated, BetSettled |
| `odds-updates` | Odds changes | OddsMarketCreated, OddsUpdated, MarketSuspended |
| `bet-placed` | New bets | BetPlacedEvent |
| `bet-settled` | Bet outcomes | BetSettledEvent |
| `liability-updates` | Risk tracking | SportbookLiabilityUpdatedEvent |

---

## 🛠️ Extending the System

### 1. Add Real Kafka Integration
```csharp
// Replace InMemoryEventPublisher with:
using Confluent.Kafka;

public class KafkaEventPublisher : IEventPublisher
{
    private readonly IProducer<string, string> _producer;

    public async Task PublishAsync<TEvent>(TEvent @event, string topic)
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

### 2. Add Database Event Store
```csharp
// Replace InMemoryEventStore with:
public class SqlEventStore : IEventStore
{
    public async Task AppendEventAsync(Guid aggregateId, DomainEvent @event)
    {
        // Serialize event to JSON
        // Insert into events table
        // Handle optimistic locking with version number
    }
}
```

### 3. Add Event Projections
```csharp
// Create read models from events
public class AccountReadModel
{
    public Guid AccountId { get; set; }
    public string Email { get; set; }
    public decimal Balance { get; set; }

    // Updated automatically when events published
}
```

### 4. Add Sagas (Multi-step Orchestration)
```csharp
// Handle complex multi-aggregate workflows
public class BetSettlementSaga
{
    // Listen to OddsUpdated events
    // When event occurs, trigger related actions
    // Coordinate between Account, Sportsbook, and OddsMarket
}
```

---

## 📚 Technology Stack

- **Language:** C# (.NET 9.0)
- **Architecture:** Domain-Driven Design (DDD)
- **Patterns:** Event Sourcing, CQRS, Mediator
- **Event Bus:** Kafka (abstracted, ready for Confluent.Kafka)
- **Data:** In-Memory Event Store (ready for SQL/EventStoreDB)

---

## ✨ Key Benefits Achieved

✅ **Complete Audit Trail** - Every action recorded as immutable events
✅ **Time Travel** - Reconstruct state at any point in time
✅ **Distributed Processing** - Events consumed by multiple systems via Kafka
✅ **Loose Coupling** - Aggregates communicate through events
✅ **Scalability** - Independent scaling of read/write concerns
✅ **Debugging** - Clear event causality chain
✅ **Testing** - Easy to test domain logic in isolation
✅ **Business Intelligence** - Rich event history for analytics

---

## 📖 References

- [Event Sourcing Pattern](https://martinfowler.com/eaaDev/EventSourcing.html)
- [CQRS Pattern](https://martinfowler.com/bliki/CQRS.html)
- [Domain-Driven Design](https://www.domainlanguage.com/ddd/)
- [Apache Kafka](https://kafka.apache.org/)
- [Aggregate Pattern](https://martinfowler.com/bliki/DDD_Aggregate.html)

---

## 🎉 Project Status: ✅ COMPLETE

All core components have been successfully implemented:
- ✅ Event Sourcing infrastructure
- ✅ CQRS pattern implementation
- ✅ Domain aggregates (Account, Sportsbook, OddsMarket)
- ✅ Event-driven architecture
- ✅ Kafka event publishing (in-memory simulation)
- ✅ Complete working demo

**Next Steps in Production:**
1. Replace in-memory store with EventStoreDB or SQL Server
2. Integrate real Kafka using Confluent.Kafka NuGet
3. Add ASP.NET Core Web API
4. Implement projections for read models
5. Add comprehensive logging and monitoring
6. Setup CI/CD pipeline
7. Deploy to Kubernetes
