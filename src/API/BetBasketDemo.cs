using System;
using System.Threading.Tasks;
using BettingSystem.Application.CQRS;
using BettingSystem.Application.Commands;
using BettingSystem.Application.Queries;
using BettingSystem.Domain.Events;
using BettingSystem.Domain.Aggregates;
using BettingSystem.Domain.Aggregates.BetBasket;
using BettingSystem.Infrastructure.Messaging;
using BettingSystem.Infrastructure.RateLimiting;

namespace BettingSystem.ConsoleApp
{
    /// <summary>
    /// Bet Basket Demo - Shopping cart for bets with Token Bucket rate limiting
    /// MAIN ENTRY POINT
    /// </summary>
    public class Program
    {
        public static async Task Main(string[] args)
        {
            Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║        Bet Basket - Shopping Cart with Token Bucket            ║");
            Console.WriteLine("║              Rate Limiting Demonstration                      ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

            // Setup Infrastructure
            var eventStore = new InMemoryEventStore();
            var eventPublisher = new InMemoryEventPublisher();
            var mediator = new SimpleMediator();

            // Token Bucket configuration
            var rateLimitConfig = new BetBasketRateLimitConfig
            {
                MaxBetsPerWindow = 50,
                TokenRefillRate = 5.0, // 5 tokens per second = ~1 bet per 200ms
                AddBetTokenCost = 1,
                RemoveBetTokenCost = 1,
                PlaceBasketTokenCost = 5
            };

            var tokenBucketManager = new TokenBucketManager(
                defaultCapacity: rateLimitConfig.MaxBetsPerWindow,
                defaultRefillRate: rateLimitConfig.TokenRefillRate);

            // Register handlers
            RegisterHandlers(mediator, eventStore, eventPublisher, tokenBucketManager, rateLimitConfig);

            var accountId = Guid.NewGuid();
            var basketId = Guid.NewGuid();

            try
            {
                // ==================== PHASE 1: CREATE ACCOUNT ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 1: Create Account");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var createAccountCmd = new CreateAccountCommand(accountId, "bettor@betting.com", "Jane Smith", 10000m);
                await mediator.SendAsync(createAccountCmd);
                Console.WriteLine("✓ Account created with $10,000 balance\n");

                // ==================== PHASE 2: CREATE BET BASKET ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 2: Create Bet Basket");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var createBasketCmd = new CreateBetBasketCommand(basketId, accountId);
                await mediator.SendAsync(createBasketCmd);
                Console.WriteLine("✓ Bet basket created\n");

                Console.WriteLine("Rate Limit Configuration:");
                Console.WriteLine($"  • Max Bets: {rateLimitConfig.MaxBetsPerWindow}");
                Console.WriteLine($"  • Refill Rate: {rateLimitConfig.TokenRefillRate} tokens/second");
                Console.WriteLine($"  • Add Bet Cost: {rateLimitConfig.AddBetTokenCost} token");
                Console.WriteLine($"  • Remove Bet Cost: {rateLimitConfig.RemoveBetTokenCost} token");
                Console.WriteLine($"  • Submit Basket Cost: {rateLimitConfig.PlaceBasketTokenCost} tokens\n");

                // ==================== PHASE 3: ADD BETS TO BASKET ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 3: Add Bets to Basket (Testing Rate Limiting)");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                // Add multiple bets rapidly
                int successfulBets = 0;
                int rateLimitedBets = 0;

                Console.WriteLine("Adding 15 bets rapidly to test rate limiting:");
                for (int i = 1; i <= 15; i++)
                {
                    try
                    {
                        var addBetCmd = new AddBetToBasketCommand(
                            basketId,
                            Guid.NewGuid(),
                            $"RACE_{i:D3}",
                            $"Horse_{i}",
                            1.50m + (i * 0.1m),
                            100m,
                            "Win"
                        );

                        await mediator.SendAsync(addBetCmd);
                        successfulBets++;

                        var availableTokens = tokenBucketManager.GetAvailableTokens(basketId);
                        Console.WriteLine($"  ✓ Bet {i:D2} added (Available tokens: {availableTokens})");
                    }
                    catch (InvalidOperationException ex)
                    {
                        rateLimitedBets++;
                        Console.WriteLine($"  ✗ Bet {i:D2} rejected - {ex.Message}");
                    }

                    // Small delay between requests
                    await Task.Delay(100);
                }

                Console.WriteLine($"\nResults:");
                Console.WriteLine($"  • Successful bets: {successfulBets}");
                Console.WriteLine($"  • Rate limited bets: {rateLimitedBets}\n");

                // ==================== PHASE 4: QUERY BASKET STATE ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 4: Query Basket State");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var basketEvents = await eventStore.GetEventsAsync(basketId);
                var basket = new BetBasketAggregate();
                basket.LoadFromHistory(basketEvents);

                Console.WriteLine($"Basket Summary:");
                Console.WriteLine($"  • Total Bets: {basket.GetBetCount()}");
                Console.WriteLine($"  • Total Stake: ${basket.GetTotalStake():F2}");
                Console.WriteLine($"  • Potential Return: ${basket.GetPotentialReturn():F2}");
                Console.WriteLine($"  • Available Tokens: {tokenBucketManager.GetAvailableTokens(basketId)}\n");

                // ==================== PHASE 5: REMOVE A BET ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 5: Remove a Bet from Basket");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                if (basket.GetBetCount() > 0)
                {
                    var betToRemove = basket.Items[0];
                    var removeBetCmd = new RemoveBetFromBasketCommand(basketId, betToRemove.BetId);
                    await mediator.SendAsync(removeBetCmd);
                    Console.WriteLine($"✓ Removed bet: {betToRemove.Selection} @ {betToRemove.Odds}\n");
                }

                // ==================== PHASE 6: SUBMIT BASKET ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 6: Submit Basket (Higher Rate Limit Cost)");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                try
                {
                    var submitCmd = new SubmitBasketCommand(basketId, accountId);
                    await mediator.SendAsync(submitCmd);
                    Console.WriteLine("✓ Basket submitted successfully\n");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"✗ Failed to submit basket - {ex.Message}\n");
                }

                // ==================== PHASE 7: EVENT HISTORY ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 7: Event History");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var allBasketEvents = await eventStore.GetEventsAsync(basketId);
                Console.WriteLine($"Total events: {allBasketEvents.Count}\n");

                var eventTypeCounts = new System.Collections.Generic.Dictionary<string, int>();
                foreach (var @event in allBasketEvents)
                {
                    var eventType = @event.GetType().Name;
                    if (!eventTypeCounts.ContainsKey(eventType))
                        eventTypeCounts[eventType] = 0;
                    eventTypeCounts[eventType]++;
                }

                Console.WriteLine("Event Breakdown:");
                foreach (var kvp in eventTypeCounts)
                {
                    Console.WriteLine($"  • {kvp.Key}: {kvp.Value}");
                }

                // ==================== PHASE 8: KAFKA TOPICS ====================
                Console.WriteLine("\n" + "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 8: Published Events to Kafka Topics");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                foreach (var topic in new[] {
                    KafkaTopics.BET_BASKET_CREATED,
                    KafkaTopics.BET_BASKET_UPDATED,
                    KafkaTopics.BET_BASKET_SUBMITTED,
                    KafkaTopics.BET_BASKET_RATE_LIMIT
                })
                {
                    var topicEvents = eventPublisher.GetTopicEvents(topic);
                    if (topicEvents.Count > 0)
                    {
                        Console.WriteLine($"Topic: {topic} ({topicEvents.Count} events)");
                        foreach (var @event in topicEvents)
                        {
                            Console.WriteLine($"  ├─ {@event.GetType().Name}");
                        }
                        Console.WriteLine();
                    }
                }

                // ==================== RATE LIMIT ANALYSIS ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("Token Bucket Analysis");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var finalTokens = tokenBucketManager.GetAvailableTokens(basketId);
                Console.WriteLine($"Final Token State:");
                Console.WriteLine($"  • Available Tokens: {finalTokens}/{rateLimitConfig.MaxBetsPerWindow}");
                Console.WriteLine($"  • Bucket Capacity: {rateLimitConfig.MaxBetsPerWindow} tokens");
                Console.WriteLine($"  • Refill Rate: {rateLimitConfig.TokenRefillRate} tokens/second");
                Console.WriteLine($"\nAt current refill rate:");
                Console.WriteLine($"  • Time to refill from 0: {rateLimitConfig.MaxBetsPerWindow / rateLimitConfig.TokenRefillRate:F1} seconds");
                Console.WriteLine($"  • Bets allowed per second: {rateLimitConfig.TokenRefillRate}");
                Console.WriteLine($"  • Bursts allowed: {rateLimitConfig.MaxBetsPerWindow} simultaneous bets\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
            }

            Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              Bet Basket Demo Complete                         ║");
            Console.WriteLine("║  Token Bucket rate limiting successfully demonstrated        ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");
        }

        static void RegisterHandlers(SimpleMediator mediator, IEventStore eventStore,
            IEventPublisher eventPublisher, ITokenBucketManager tokenBucketManager,
            BetBasketRateLimitConfig rateLimitConfig)
        {
            // Account Handlers
            mediator.RegisterCommandHandler(new CreateAccountCommandHandler(eventStore));
            mediator.RegisterCommandHandler(new DepositFundsCommandHandler(eventStore));
            mediator.RegisterCommandHandler(new WithdrawFundsCommandHandler(eventStore));

            // Bet Basket Handlers
            mediator.RegisterCommandHandler(new CreateBetBasketCommandHandler(eventStore, eventPublisher));
            mediator.RegisterCommandHandler(new AddBetToBasketCommandHandler(
                eventStore, eventPublisher, tokenBucketManager, rateLimitConfig));
            mediator.RegisterCommandHandler(new RemoveBetFromBasketCommandHandler(
                eventStore, eventPublisher, tokenBucketManager, rateLimitConfig));
            mediator.RegisterCommandHandler(new ClearBasketCommandHandler(eventStore, eventPublisher));
            mediator.RegisterCommandHandler(new SubmitBasketCommandHandler(
                eventStore, eventPublisher, tokenBucketManager, rateLimitConfig));
        }
    }
}
