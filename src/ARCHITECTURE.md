# Event Sourcing & CQRS Example Project

This is a simple demonstration project showing how to implement **Event Sourcing** and **CQRS** (Command Query Responsibility Segregation) patterns in a .NET Core betting system.

## Project Structure

```
src/
├── Domain/                 # Domain layer - Core business logic
│   ├── Events/
│   │   ├── DomainEvent.cs         # Base class for all domain events
│   │   └── EventStore.cs          # Event store interface and in-memory implementation
│   ├── Aggregates/
│   │   ├── Account.cs             # Account aggregate root (Event Sourced)
│   │   └── AccountEvents.cs       # Account domain events
│   └── AggregateRoot.cs           # Base class for aggregates
│
├── Application/            # Application layer - Use cases and business rules
│   ├── CQRS/
│   │   ├── Commands.cs             # Command interfaces
│   │   ├── Queries.cs              # Query interfaces
│   │   └── Mediator.cs             # Simple mediator implementation
│   ├── Commands/
│   │   ├── AccountCommands.cs      # Account commands
│   │   └── AccountCommandHandlers.cs # Command handlers
│   └── Queries/
│       ├── AccountQueries.cs       # Account queries
│       └── AccountQueryHandlers.cs # Query handlers
│
└── API/                    # Presentation layer
    └── Program.cs          # Console demo application
```

## Key Concepts

### Event Sourcing
Event Sourcing is an architectural pattern where all changes to application state are stored as a sequence of immutable events. Instead of storing just the current state, we store the entire history of state changes.

**Benefits:**
- Complete audit trail of all changes
- Time travel - reconstruct state at any point
- Event replay for debugging and analytics
- Natural fit for distributed systems

### CQRS (Command Query Responsibility Segregation)
CQRS separates read and write operations into different models:

- **Commands**: Operations that modify state (CreateAccount, Deposit, Withdraw)
- **Queries**: Operations that read state (GetAccountBalance, GetAccountDetails)

**Benefits:**
- Optimized read and write models
- Independent scaling of reads and writes
- Clear separation of concerns
- Easier testing

## How It Works

### 1. Creating an Account (Command)
```
User Request
    ↓
CreateAccountCommand
    ↓
CreateAccountCommandHandler (processes command)
    ↓
Account.CreateNew() (raises AccountCreatedEvent)
    ↓
EventStore.AppendEventAsync() (persists event)
    ↓
Done
```

### 2. Querying Account Details (Query)
```
User Request
    ↓
GetAccountDetailsQuery
    ↓
GetAccountDetailsQueryHandler (processes query)
    ↓
EventStore.GetEventsAsync() (retrieves event history)
    ↓
Account.LoadFromHistory() (reconstructs state from events)
    ↓
Return AccountDetailDto
    ↓
Done
```

### 3. State Reconstruction
When an account is queried, its state is reconstructed by replaying all events:

```
AccountCreatedEvent (Balance = 1000)
    +
FundsDepositedEvent (Amount = 500)
    +
FundsWithdrawnEvent (Amount = 300)
    =
Final State (Balance = 1200)
```

## Event Entities

### AccountCreatedEvent
```csharp
{
  AccountId: Guid,
  Email: string,
  Name: string,
  InitialBalance: decimal,
  Version: int,
  OccurredAt: DateTime
}
```

### FundsDepositedEvent
```csharp
{
  AccountId: Guid,
  Amount: decimal,
  Version: int,
  OccurredAt: DateTime
}
```

### FundsWithdrawnEvent
```csharp
{
  AccountId: Guid,
  Amount: decimal,
  Version: int,
  OccurredAt: DateTime
}
```

## Running the Demo

1. Ensure you have .NET 6.0 or higher installed
2. Navigate to the project directory
3. Run:
   ```bash
   dotnet run --project src/API/Program.cs
   ```

The demo will:
1. Create a new account with initial balance of $1000
2. Query and display account details
3. Deposit $500
4. Query and display updated balance
5. Withdraw $300
6. Display final account state
7. Show complete event history

## Example Output
```
=== Betting System - Event Sourcing & CQRS Demo ===

1. Creating a new account...
   ✓ Account created successfully

2. Querying account details...
   Account ID: [guid]
   Name: John Doe
   Email: john@example.com
   Balance: $1000

3. Depositing $500...
   ✓ Deposit successful

4. Checking balance...
   Current Balance: $1500

5. Withdrawing $300...
   ✓ Withdrawal successful

6. Final account state...
   Final Balance: $1200

7. Event History:
   - [1] AccountCreated at 2025-11-09 10:30:45
   - [2] FundsDeposited at 2025-11-09 10:30:46
   - [3] FundsWithdrawn at 2025-11-09 10:30:47

=== Demo Complete ===
```

## Architecture Patterns Used

1. **Domain-Driven Design (DDD)**
   - Aggregate pattern (Account)
   - Domain events
   - Value objects
   - Ubiquitous language

2. **Event Sourcing**
   - Event store
   - Event replay
   - Immutable events
   - Event versioning

3. **CQRS**
   - Command handlers
   - Query handlers
   - Mediator pattern
   - Separation of read/write concerns

4. **Mediator Pattern**
   - Decouples command/query senders from handlers
   - Centralizes request routing

## Extending the Project

### Add a New Aggregate
1. Create a new aggregate class inheriting from `AggregateRoot`
2. Define domain events for that aggregate
3. Implement `ApplyEvent()` method
4. Create commands and queries
5. Implement handlers

### Add Event Persistence
Replace `InMemoryEventStore` with a persistent implementation:
- EventStoreDB (specialized event store)
- SQL Server with custom schema
- PostgreSQL with JSON storage
- MongoDB

### Add Event Handlers (Event Sourcing + Pub/Sub)
Implement projections to create read models:
```csharp
public interface IEventHandler<in TEvent> where TEvent : DomainEvent
{
    Task Handle(TEvent @event);
}
```

### Add REST API
Create a web API layer using ASP.NET Core:
```csharp
[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAccountCommand cmd)
    {
        await _mediator.SendAsync(cmd);
        return CreatedAtAction(nameof(GetAccount), new { id = cmd.AccountId });
    }
}
```

## Further Reading

- [Event Sourcing Pattern - Microsoft](https://docs.microsoft.com/en-us/azure/architecture/patterns/event-sourcing)
- [CQRS Pattern - Microsoft](https://docs.microsoft.com/en-us/azure/architecture/patterns/cqrs)
- [Domain-Driven Design - Eric Evans](https://www.domainlanguage.com/ddd/)
- [EventStoreDB Documentation](https://eventstore.com/docs/)
- [MediatR NuGet Package](https://github.com/jbogard/MediatR)

## Notes

- This is an educational example with simplified implementations
- `InMemoryEventStore` is suitable only for learning and testing
- In production, use a proper event store (EventStoreDB, SQL Server, etc.)
- Consider using MediatR library instead of the custom SimpleMediator
- Add proper logging, error handling, and validation in production code
