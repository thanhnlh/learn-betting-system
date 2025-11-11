using System;

namespace BettingSystem.ConsoleApp
{
    /// <summary>
    /// Demo selector helper - Run EventDrivenDemo as main entry point
    /// To run BasicDemo instead, change the startup object in BettingSystem.csproj
    /// </summary>
    public static class DemoSelector
    {
        public const string BASIC_DEMO = "Basic Demo (Account & Wallet Management)";
        public const string EVENT_DRIVEN_DEMO = "Event-Driven Demo (Sportsbooks, Odds Engine & Kafka)";
    }
}
