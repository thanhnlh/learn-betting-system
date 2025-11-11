using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BettingSystem.Application.Facades;
using BettingSystem.Domain.Sports;
using BettingSystem.Domain.Sports.Factories;

namespace BettingSystem.ConsoleApp
{
    /// <summary>
    /// Demo showing Factory and Facade patterns for multi-sport betting
    /// </summary>
    public class MultiSportBettingDemo
    {
        public static async Task RunDemo(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     Multi-Sport Betting System: Factory & Facade Patterns      ║");
            Console.WriteLine("║     Demonstrates: Factory Method, Strategy, and Facade         ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

            var accountId = Guid.NewGuid();
            var sportbookId = Guid.NewGuid();

            // Initialize facade (hides complexity)
            var bettingFacade = new MultiSportBettingFacade();

            try
            {
                // ==================== PHASE 1: SPORT TYPES & RULES ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 1: Display Supported Sports & Their Rules");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var supportedSports = bettingFacade.GetSupportedSports();
                foreach (var sport in supportedSports)
                {
                    var rules = bettingFacade.GetSportRules(sport);
                    var (minStake, maxStake) = rules.GetStakeLimits();

                    Console.WriteLine($"🏀 {sport}");
                    Console.WriteLine($"   Selection Types: {string.Join(", ", rules.GetSupportedSelectionTypes().GetRange(0, Math.Min(3, rules.GetSupportedSelectionTypes().Count)))}...");
                    Console.WriteLine($"   Stake Range: ${minStake} - ${maxStake}");
                    Console.WriteLine($"   Vigorish: {rules.GetVig() * 100}%\n");
                }

                // ==================== PHASE 2: SINGLE BETS (FACTORY) ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 2: Single Bets with Sport-Specific Rules (Factory Pattern)");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                // Football Single Bet
                Console.WriteLine("🏈 Football Single Bet:");
                var footballBet = await bettingFacade.PlaceSingleBetAsync(
                    accountId, sportbookId,
                    SportType.Football,
                    "Manchester United vs Liverpool",
                    "Manchester United",
                    "HomeWin",
                    1.85m,
                    100m
                );

                if (footballBet.Success)
                {
                    DisplayBetResult(footballBet.Bet!);
                }

                // Basketball Single Bet
                Console.WriteLine("\n🏀 Basketball Single Bet:");
                var basketballBet = await bettingFacade.PlaceSingleBetAsync(
                    accountId, sportbookId,
                    SportType.Basketball,
                    "Lakers vs Celtics",
                    "Lakers",
                    "MoneyLine",
                    1.95m,
                    150m
                );

                if (basketballBet.Success)
                {
                    DisplayBetResult(basketballBet.Bet!);
                }

                // Tennis Single Bet
                Console.WriteLine("\n🎾 Tennis Single Bet:");
                var tennisBet = await bettingFacade.PlaceSingleBetAsync(
                    accountId, sportbookId,
                    SportType.Tennis,
                    "Djokovic vs Nadal",
                    "Djokovic",
                    "Win",
                    1.72m,
                    75m
                );

                if (tennisBet.Success)
                {
                    DisplayBetResult(tennisBet.Bet!);
                }

                // Horse Racing Single Bet
                Console.WriteLine("\n🐴 Horse Racing Single Bet:");
                var horseBet = await bettingFacade.PlaceSingleBetAsync(
                    accountId, sportbookId,
                    SportType.HorseRacing,
                    "Royal Ascot Race 5",
                    "Secretariat",
                    "Win",
                    3.50m,
                    50m
                );

                if (horseBet.Success)
                {
                    DisplayBetResult(horseBet.Bet!);
                }

                // ==================== PHASE 3: PARLAY BET (FACADE) ====================
                Console.WriteLine("\n" + "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 3: Parlay Bet Across Multiple Sports (Facade Pattern)");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var parlayGames = new List<GameSelection>
                {
                    new GameSelection
                    {
                        GameId = Guid.NewGuid(),
                        Sport = SportType.Football,
                        EventName = "Real Madrid vs PSG",
                        SelectionName = "Real Madrid",
                        SelectionType = "HomeWin",
                        Odds = 1.75m,
                        Rules = bettingFacade.GetSportRules(SportType.Football),
                        EventTime = DateTime.UtcNow.AddHours(3)
                    },
                    new GameSelection
                    {
                        GameId = Guid.NewGuid(),
                        Sport = SportType.Basketball,
                        EventName = "Warriors vs Clippers",
                        SelectionName = "Warriors",
                        SelectionType = "MoneyLine",
                        Odds = 1.88m,
                        Rules = bettingFacade.GetSportRules(SportType.Basketball),
                        EventTime = DateTime.UtcNow.AddHours(4)
                    },
                    new GameSelection
                    {
                        GameId = Guid.NewGuid(),
                        Sport = SportType.Tennis,
                        EventName = "Alcaraz vs Sinner",
                        SelectionName = "Alcaraz",
                        SelectionType = "Win",
                        Odds = 1.65m,
                        Rules = bettingFacade.GetSportRules(SportType.Tennis),
                        EventTime = DateTime.UtcNow.AddHours(5)
                    }
                };

                Console.WriteLine("3-Leg Parlay: Football + Basketball + Tennis");
                var parlayResult = await bettingFacade.PlaceParlayBetAsync(accountId, sportbookId, parlayGames, 100m);

                if (parlayResult.Success)
                {
                    DisplayBetResult(parlayResult.Bet!);
                    Console.WriteLine($"\n✓ All selections combined from different sports");
                    Console.WriteLine($"  Odds multiply: 1.75 × 1.88 × 1.65 = {1.75 * 1.88 * 1.65:F2}");
                }
                else
                {
                    Console.WriteLine($"   ✗ Parlay failed: {parlayResult.Message}");
                    foreach (var error in parlayResult.Errors)
                        Console.WriteLine($"     - {error}");
                }

                // ==================== PHASE 4: TEASER BET ====================
                Console.WriteLine("\n" + "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 4: Teaser Bet with Adjusted Odds");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                var teaserGames = new List<GameSelection>
                {
                    new GameSelection
                    {
                        GameId = Guid.NewGuid(),
                        Sport = SportType.Basketball,
                        EventName = "Celtics vs Nets (Spread)",
                        SelectionName = "Celtics -5",
                        SelectionType = "Spread",
                        Odds = 1.91m,
                        Rules = bettingFacade.GetSportRules(SportType.Basketball),
                        EventTime = DateTime.UtcNow.AddHours(2)
                    },
                    new GameSelection
                    {
                        GameId = Guid.NewGuid(),
                        Sport = SportType.Basketball,
                        EventName = "Knicks vs Hawks (Spread)",
                        SelectionName = "Knicks +3",
                        SelectionType = "Spread",
                        Odds = 1.90m,
                        Rules = bettingFacade.GetSportRules(SportType.Basketball),
                        EventTime = DateTime.UtcNow.AddHours(3)
                    }
                };

                Console.WriteLine("2-Leg Teaser: 6-point adjustment on Spread & Spread");
                var teaserResult = await bettingFacade.PlaceTeaserBetAsync(accountId, sportbookId, teaserGames, 100m);

                if (teaserResult.Success)
                {
                    DisplayBetResult(teaserResult.Bet!);
                    Console.WriteLine($"\n✓ Teaser benefit: Better odds by adjusting spreads");
                    Console.WriteLine($"  Original odds would be: 1.91 × 1.90 = {1.91 * 1.90:F2}");
                }
                else
                {
                    Console.WriteLine($"   ✗ Teaser failed: {teaserResult.Message}");
                    foreach (var error in teaserResult.Errors)
                        Console.WriteLine($"     - {error}");
                }

                // ==================== PHASE 5: VALIDATION EXAMPLES ====================
                Console.WriteLine("\n" + "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 5: Sport-Specific Validation Examples");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                // Test invalid odds for Football
                Console.WriteLine("Testing invalid Football odds (too high):");
                var footballRules = bettingFacade.GetSportRules(SportType.Football);
                var validation1 = footballRules.ValidateBet(1000m, 100m, "HomeWin");
                Console.WriteLine($"  Result: {(validation1.IsValid ? "✓ Valid" : "✗ Invalid - " + validation1.Message)}\n");

                // Test invalid stake for Basketball
                Console.WriteLine("Testing invalid Basketball stake (too low):");
                var basketballRules = bettingFacade.GetSportRules(SportType.Basketball);
                var validation2 = basketballRules.ValidateBet(1.90m, 1m, "MoneyLine");
                Console.WriteLine($"  Result: {(validation2.IsValid ? "✓ Valid" : "✗ Invalid - " + validation2.Message)}\n");

                // Test invalid selection type for Tennis
                Console.WriteLine("Testing invalid Tennis selection type:");
                var tennisRules = bettingFacade.GetSportRules(SportType.Tennis);
                var validation3 = tennisRules.ValidateBet(1.75m, 50m, "InvalidType");
                Console.WriteLine($"  Result: {(validation3.IsValid ? "✓ Valid" : "✗ Invalid - " + validation3.Message)}\n");

                // ==================== PHASE 6: FACTORY STATISTICS ====================
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("PHASE 6: Design Patterns Summary");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

                Console.WriteLine("✓ Factory Pattern (Sport Rules Factory):");
                Console.WriteLine("  - Creates sport-specific rules objects");
                Console.WriteLine("  - Encapsulates rule creation logic");
                Console.WriteLine("  - Easy to add new sports without modifying existing code\n");

                Console.WriteLine("✓ Strategy Pattern (Bet Calculation Strategies):");
                Console.WriteLine("  - Single bet strategy");
                Console.WriteLine("  - Parlay strategy (multiply odds)");
                Console.WriteLine("  - Teaser strategy (adjust odds)");
                Console.WriteLine("  - Easy to swap calculation algorithms\n");

                Console.WriteLine("✓ Facade Pattern (Multi-Sport Betting Facade):");
                Console.WriteLine("  - Simplifies complex multi-sport operations");
                Console.WriteLine("  - Hides factory and strategy complexity");
                Console.WriteLine("  - Provides clean interface for clients\n");

                Console.WriteLine("✓ Benefits Achieved:");
                Console.WriteLine("  ✓ Sport-specific rules separated by factory");
                Console.WriteLine("  ✓ Different bet types via different strategies");
                Console.WriteLine("  ✓ Easy extension to new sports (add to factory)");
                Console.WriteLine("  ✓ Easy extension to new bet types (add to strategies)");
                Console.WriteLine("  ✓ Complex logic hidden behind simple facade");
                Console.WriteLine("  ✓ Type-safe with compile-time checking");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
            }

            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║  Multi-Sport Betting Demo Complete                              ║");
            Console.WriteLine("║  Factory and Facade patterns successfully demonstrated          ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");
        }

        static void DisplayBetResult(MultiGameBet bet)
        {
            Console.WriteLine($"   ✓ Bet Placed Successfully!");
            Console.WriteLine($"     Bet ID: {bet.BetId}");
            Console.WriteLine($"     Type: {bet.Type}");
            Console.WriteLine($"     Stake: ${bet.TotalStake}");
            Console.WriteLine($"     Combined Odds: {bet.CalculatedOdds:F2}");
            Console.WriteLine($"     Potential Win: ${bet.PotentialWinnings:F2}");
            Console.WriteLine($"     Sportsbook Liability: ${bet.TotalLiability:F2}");
        }
    }
}
