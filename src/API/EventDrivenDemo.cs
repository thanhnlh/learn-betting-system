using System;
using System.Threading.Tasks;
using BettingSystem.Application.CQRS;
using BettingSystem.Application.Commands;
using BettingSystem.Application.Queries;
using BettingSystem.Domain.Events;
using BettingSystem.Domain.Aggregates;
using BettingSystem.Domain.Aggregates.Sportsbooks;
using BettingSystem.Domain.Aggregates.OddsEngine;
using BettingSystem.Infrastructure.Messaging;

namespace BettingSystem.ConsoleApp
{
    /// <summary>
    /// Extended console application demonstrating Event-Driven Architecture with Sportsbooks,
    /// Odds Engine, and Kafka event publishing.
    /// </summary>
    public class EventDrivenDemo
    {
        public static async Task RunDemo(string[] args)
        {
            Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║  Event-Driven Betting System: Sportsbooks & Odds Engine        ║");
            Console.WriteLine("║  Pattern: Event Sourcing + CQRS + Kafka Event Publishing      ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

            // Setup Infrastructure
            var eventStore = new InMemoryEventStore();
            var eventPublisher = new InMemoryEventPublisher();
            var eventSubscriber = new InMemoryEventSubscriber();
            var mediator = new SimpleMediator();

            // Register all handlers
            RegisterHandlers(mediator, eventStore, eventPublisher);

            var accountId = Guid.NewGuid();
            var sportbookId = Guid.NewGuid();
            var marketId = Guid.NewGuid();

            try
            {
                // ==================== PHASE 1: SETUP ACCOUNTS ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 1: Setup Player Account & Deposit Funds");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                // Create account
                var createCommand = new CreateAccountCommand(accountId, "player@betting.com", "John Bettor", 5000m);
                await mediator.SendAsync(createCommand);
                Console.WriteLine("✓ Player account created with $5,000 balance\n");

                // ==================== PHASE 2: CREATE SPORTSBOOK ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 2: Create Sportsbook");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var createSportbookCmd = new CreateSportbookCommand(sportbookId, "BetKing", "UK");
                await mediator.SendAsync(createSportbookCmd);
                Console.WriteLine("✓ Sportsbook 'BetKing' created\n");

                // ==================== PHASE 3: CREATE ODDS MARKET ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 3: Create Odds Market");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var eventTime = DateTime.UtcNow.AddHours(2);
                var createMarketCmd = new CreateOddsMarketCommand(marketId, "MATCH_20251109_101", "Football", eventTime);
                await mediator.SendAsync(createMarketCmd);
                Console.WriteLine("✓ Odds Market created for Football match\n");

                // ==================== PHASE 4: UPDATE ODDS ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 4: Update Odds (Real-time odds movement)");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var updateOdds1 = new UpdateOddsCommand(marketId, "Home", 1.50m, 1.65m, 10000m, 8000m);
                await mediator.SendAsync(updateOdds1);
                Console.WriteLine("✓ Home odds updated: 1.50 → 1.65 (Back Volume: $10k, Lay Volume: $8k)\n");

                var updateOdds2 = new UpdateOddsCommand(marketId, "Away", 2.50m, 2.40m, 5000m, 6000m);
                await mediator.SendAsync(updateOdds2);
                Console.WriteLine("✓ Away odds updated: 2.50 → 2.40 (Back Volume: $5k, Lay Volume: $6k)\n");

                // ==================== PHASE 5: PLACE BETS ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 5: Place Bets");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var bet1 = new PlaceBetCommand(
                    sportbookId,
                    Guid.NewGuid(),
                    accountId,
                    "MATCH_20251109_101",
                    "Home",
                    1.65m,
                    500m
                );
                await mediator.SendAsync(bet1);
                Console.WriteLine("✓ BET #1: $500 on Home @ 1.65 (Potential win: $825)\n");

                var bet2 = new PlaceBetCommand(
                    sportbookId,
                    Guid.NewGuid(),
                    accountId,
                    "MATCH_20251109_101",
                    "Away",
                    2.40m,
                    300m
                );
                await mediator.SendAsync(bet2);
                Console.WriteLine("✓ BET #2: $300 on Away @ 2.40 (Potential win: $720)\n");

                // ==================== PHASE 6: MARKET SUSPENSION ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 6: Market Suspension (match started)");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var suspendCmd = new SuspendMarketCommand(marketId, "Match has started - no more bets accepted");
                await mediator.SendAsync(suspendCmd);
                Console.WriteLine("✓ Market suspended - match in progress\n");

                // ==================== PHASE 7: QUERY STATE ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 7: Query Current State");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var accountQuery = new GetAccountDetailsQuery(accountId);
                var account = await mediator.SendAsync<GetAccountDetailsQuery, AccountDetailDto>(accountQuery);
                Console.WriteLine($"Player Account Summary:");
                Console.WriteLine($"  Name: {account.Name}");
                Console.WriteLine($"  Email: {account.Email}");
                Console.WriteLine($"  Current Balance: ${account.Balance}\n");

                // ==================== PHASE 8: EVENT HISTORY ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 8: Event History & Audit Trail");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                Console.WriteLine("Account Events:");
                var accountEvents = await eventStore.GetEventsAsync(accountId);
                foreach (var @event in accountEvents)
                {
                    Console.WriteLine($"  [{@event.Version}] {@event.GetType().Name} - {@event.OccurredAt:HH:mm:ss}");
                }

                Console.WriteLine("\nSportsbook Events:");
                var sportbookEvents = await eventStore.GetEventsAsync(sportbookId);
                foreach (var @event in sportbookEvents)
                {
                    Console.WriteLine($"  [{@event.Version}] {@event.GetType().Name} - {@event.OccurredAt:HH:mm:ss}");
                }

                Console.WriteLine("\nOdds Market Events:");
                var marketEvents = await eventStore.GetEventsAsync(marketId);
                foreach (var @event in marketEvents)
                {
                    Console.WriteLine($"  [{@event.Version}] {@event.GetType().Name} - {@event.OccurredAt:HH:mm:ss}");
                }

                // ==================== KAFKA EVENT LOG ====================
                Console.WriteLine("\n" + "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("KAFKA EVENT LOG (Published Events)");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                foreach (var topic in new[] {
                    KafkaTopics.SPORTSBOOK_EVENTS,
                    KafkaTopics.ODDS_UPDATES,
                    KafkaTopics.BET_PLACED,
                    KafkaTopics.LIABILITY_UPDATES
                })
                {
                    var topicEvents = eventPublisher.GetTopicEvents(topic);
                    if (topicEvents.Count > 0)
                    {
                        Console.WriteLine($"Topic: {topic}");
                        foreach (var @event in topicEvents)
                        {
                            Console.WriteLine($"  ├─ {@event.GetType().Name}");
                        }
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
            }

            Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║  Event-Driven Demo Complete                                   ║");
            Console.WriteLine("║  All events have been sourced and published to Kafka topics   ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");
        }

        static void RegisterHandlers(SimpleMediator mediator, IEventStore eventStore, IEventPublisher eventPublisher)
        {
            // Account Handlers
            mediator.RegisterCommandHandler(new CreateAccountCommandHandler(eventStore));
            mediator.RegisterCommandHandler(new DepositFundsCommandHandler(eventStore));
            mediator.RegisterCommandHandler(new WithdrawFundsCommandHandler(eventStore));
            mediator.RegisterQueryHandler(new GetAccountBalanceQueryHandler(eventStore));
            mediator.RegisterQueryHandler(new GetAccountDetailsQueryHandler(eventStore));

            // Sportsbook & Odds Handlers
            mediator.RegisterCommandHandler(new CreateSportbookCommandHandler(eventStore, eventPublisher));
            mediator.RegisterCommandHandler(new PlaceBetCommandHandler(eventStore, eventPublisher));
            mediator.RegisterCommandHandler(new CreateOddsMarketCommandHandler(eventStore, eventPublisher));
            mediator.RegisterCommandHandler(new UpdateOddsCommandHandler(eventStore, eventPublisher));
            mediator.RegisterCommandHandler(new SuspendMarketCommandHandler(eventStore, eventPublisher));
        }
    }
}
