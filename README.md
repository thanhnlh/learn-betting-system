# Learn Betting System

A comprehensive learning project to build a scalable betting system using modern architectural patterns and cloud technologies.

## Overview

This project demonstrates how to build a betting system using **Event-Driven Architecture**, **Event Sourcing**, and **CQRS (Command Query Responsibility Segregation)** patterns. The implementation leverages AWS and enterprise-grade technologies to create a high-throughput, fault-tolerant system.

Reference: [AWS Sports Betting Architecture](https://docs.aws.amazon.com/architecture-diagrams/latest/sports-betting-architecture/sports-betting-architecture.html)

## Tech Stack

* **.NET Core** and **C#** - Core development language
* **Event-Driven Architecture** - System design pattern
* **Event Sourcing & CQRS** - Application architecture patterns
* **xUnit** - Unit testing framework

## Core Components

* **PAM (Player Account Management)** - User account and profile management
* **Wallets** - User balance and fund management
* **Sportsbooks** - Sports betting interface and management
* **Odds Engine** - Real-time odds calculation and updates
* **Risk/Fraud** - Risk management and fraud detection
* **Promo** - Promotional campaigns and bonuses
* **Bet Basket** - Shopping cart for bets with Token Bucket algorithm rate limiting
* **DataFeed** - Real-time data ingestion and processing

## Testing

The project includes comprehensive unit tests using **xUnit** framework with 20+ test cases covering:

### Test Coverage

#### Domain Layer Tests
- **AccountAggregateTests** (10 tests)
  - Account creation with initial balance
  - Deposit operations with valid/invalid amounts
  - Withdrawal operations with balance validation
  - Complex multi-operation scenarios
  - Edge cases (zero/negative amounts)

- **SportsbookAggregateTests** (10 tests)
  - Sportsbook creation
  - Bet placement with liability tracking
  - Multiple concurrent bets
  - Bet settlement (wins/losses)
  - Liability calculation and updates
  - Edge cases (invalid odds, zero stake)

### Running Tests

```bash
# Run all tests
dotnet test tests/BettingSystem.Tests/BettingSystem.Tests.csproj

# Run specific test class
dotnet test tests/BettingSystem.Tests/BettingSystem.Tests.csproj --filter "AccountAggregateTests"

# Run with verbose output
dotnet test tests/BettingSystem.Tests/BettingSystem.Tests.csproj --logger "console;verbosity=normal"
```

### Test Results

```
Total tests: 20
Passed: 20
Failed: 0
Duration: ~33ms
```

## Building and Running

```bash
# Build the project
dotnet build

# Run the main application
dotnet run

# Run tests
dotnet test
```