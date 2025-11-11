using System;
using System.Text.Json;
using BettingSystem.Domain.Events;

namespace BettingSystem.Infrastructure.Messaging
{
    /// <summary>
    /// Event serialization utilities for Kafka messaging.
    /// </summary>
    public class EventSerializer
    {
        public static string SerializeEvent<TEvent>(TEvent @event) where TEvent : DomainEvent
        {
            var json = JsonSerializer.Serialize(new
            {
                EventType = @event.GetType().Name,
                EventId = @event.EventId,
                Version = @event.Version,
                OccurredAt = @event.OccurredAt,
                Data = @event
            });
            return json;
        }

        public static DomainEvent DeserializeEvent(string json, Type eventType)
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return (DomainEvent)JsonSerializer.Deserialize(json, eventType, options)!;
        }
    }

    /// <summary>
    /// Kafka topics configuration.
    /// </summary>
    public static class KafkaTopics
    {
        public const string ACCOUNT_EVENTS = "account-events";
        public const string SPORTSBOOK_EVENTS = "sportsbook-events";
        public const string ODDS_UPDATES = "odds-updates";
        public const string BET_PLACED = "bet-placed";
        public const string BET_SETTLED = "bet-settled";
        public const string LIABILITY_UPDATES = "liability-updates";

        // Bet Basket Topics
        public const string BET_BASKET_CREATED = "bet-basket-created";
        public const string BET_BASKET_UPDATED = "bet-basket-updated";
        public const string BET_BASKET_SUBMITTED = "bet-basket-submitted";
        public const string BET_BASKET_RATE_LIMIT = "bet-basket-rate-limit";
    }
}
