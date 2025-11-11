using System;
using System.Threading.Tasks;
using BettingSystem.Application.CQRS;
using BettingSystem.Application.Commands;
using BettingSystem.Application.Queries;
using BettingSystem.Domain.Events;
using BettingSystem.Domain.Aggregates;

namespace BettingSystem.ConsoleApp
{
    /// <summary>
    /// Simple console application demonstrating Event Sourcing and CQRS.
    /// </summary>
    public class BasicDemoProgram
    {
        public static async Task RunDemo(string[] args)
        {
            Console.WriteLine("=== Betting System - Event Sourcing & CQRS Demo ===\n");

            // Setup
            var eventStore = new InMemoryEventStore();
            var mediator = new SimpleMediator();

            // Register handlers
            mediator.RegisterCommandHandler(new CreateAccountCommandHandler(eventStore));
            mediator.RegisterCommandHandler(new DepositFundsCommandHandler(eventStore));
            mediator.RegisterCommandHandler(new WithdrawFundsCommandHandler(eventStore));
            mediator.RegisterQueryHandler(new GetAccountBalanceQueryHandler(eventStore));
            mediator.RegisterQueryHandler(new GetAccountDetailsQueryHandler(eventStore));

            var accountId = Guid.NewGuid();

            try
            {
                // 1. Create Account
                Console.WriteLine("1. Creating a new account...");
                var createCommand = new CreateAccountCommand(
                    accountId,
                    "john@example.com",
                    "John Doe",
                    1000m
                );
                await mediator.SendAsync(createCommand);
                Console.WriteLine("   ✓ Account created successfully\n");

                // 2. Query Account Details
                Console.WriteLine("2. Querying account details...");
                var accountQuery = new GetAccountDetailsQuery(accountId);
                var account = await mediator.SendAsync<GetAccountDetailsQuery, AccountDetailDto>(accountQuery);
                Console.WriteLine($"   Account ID: {account.AccountId}");
                Console.WriteLine($"   Name: {account.Name}");
                Console.WriteLine($"   Email: {account.Email}");
                Console.WriteLine($"   Balance: ${account.Balance}\n");

                // 3. Deposit Funds
                Console.WriteLine("3. Depositing $500...");
                var depositCommand = new DepositFundsCommand(accountId, 500m);
                await mediator.SendAsync(depositCommand);
                Console.WriteLine("   ✓ Deposit successful\n");

                // 4. Query Balance
                Console.WriteLine("4. Checking balance...");
                var balanceQuery = new GetAccountBalanceQuery(accountId);
                var balance = await mediator.SendAsync<GetAccountBalanceQuery, decimal>(balanceQuery);
                Console.WriteLine($"   Current Balance: ${balance}\n");

                // 5. Withdraw Funds
                Console.WriteLine("5. Withdrawing $300...");
                var withdrawCommand = new WithdrawFundsCommand(accountId, 300m);
                await mediator.SendAsync(withdrawCommand);
                Console.WriteLine("   ✓ Withdrawal successful\n");

                // 6. Final Balance
                Console.WriteLine("6. Final account state...");
                var finalAccount = await mediator.SendAsync<GetAccountDetailsQuery, AccountDetailDto>(new GetAccountDetailsQuery(accountId));
                Console.WriteLine($"   Final Balance: ${finalAccount.Balance}\n");

                // 7. Display Event History
                Console.WriteLine("7. Event History:");
                var allEvents = await eventStore.GetEventsAsync(accountId);
                foreach (var @event in allEvents)
                {
                    Console.WriteLine($"   - [{@event.Version}] {GetEventName(@event)} at {@event.OccurredAt:yyyy-MM-dd HH:mm:ss}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
            }

            Console.WriteLine("\n=== Demo Complete ===");
        }

        static string GetEventName(DomainEvent @event)
        {
            return @event switch
            {
                AccountCreatedEvent => "AccountCreated",
                FundsDepositedEvent => "FundsDeposited",
                FundsWithdrawnEvent => "FundsWithdrawn",
                _ => @event.GetType().Name
            };
        }
    }
}
