using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BettingSystem.Domain.Events;

namespace BettingSystem.Infrastructure.Messaging
{
    /// <summary>
    /// Event publishing interfaces for Kafka integration.
    /// </summary>

    public interface IEventPublisher
    {
        Task PublishAsync<TEvent>(TEvent @event, string topic) where TEvent : DomainEvent;
        Task PublishBatchAsync<TEvent>(List<TEvent> events, string topic) where TEvent : DomainEvent;
    }

    public interface IEventSubscriber
    {
        Task SubscribeAsync<TEvent>(string topic, Func<TEvent, Task> handler) where TEvent : DomainEvent;
        Task UnsubscribeAsync(string topic);
    }

    /// <summary>
    /// In-memory event publisher for demonstration.
    /// In production, use Confluent.Kafka or similar.
    /// </summary>
    public class InMemoryEventPublisher : IEventPublisher
    {
        private readonly Dictionary<string, List<DomainEvent>> _eventLog = new();

        public Task PublishAsync<TEvent>(TEvent @event, string topic) where TEvent : DomainEvent
        {
            if (!_eventLog.ContainsKey(topic))
            {
                _eventLog[topic] = new List<DomainEvent>();
            }

            _eventLog[topic].Add(@event);
            Console.WriteLine($"[EVENT PUBLISHED] Topic: {topic}, Event: {@event.GetType().Name}, ID: {@event.EventId}");
            return Task.CompletedTask;
        }

        public Task PublishBatchAsync<TEvent>(List<TEvent> events, string topic) where TEvent : DomainEvent
        {
            foreach (var @event in events)
            {
                PublishAsync(@event, topic).Wait();
            }
            return Task.CompletedTask;
        }

        public List<DomainEvent> GetTopicEvents(string topic)
        {
            return _eventLog.TryGetValue(topic, out var events) ? events : new List<DomainEvent>();
        }
    }

    /// <summary>
    /// In-memory event subscriber for demonstration.
    /// </summary>
    public class InMemoryEventSubscriber : IEventSubscriber
    {
        private readonly Dictionary<string, List<Delegate>> _handlers = new();

        public async Task SubscribeAsync<TEvent>(string topic, Func<TEvent, Task> handler) where TEvent : DomainEvent
        {
            if (!_handlers.ContainsKey(topic))
            {
                _handlers[topic] = new List<Delegate>();
            }

            _handlers[topic].Add(handler);
            Console.WriteLine($"[SUBSCRIBER REGISTERED] Topic: {topic}, Handler: {handler.Method.Name}");
            await Task.CompletedTask;
        }

        public Task UnsubscribeAsync(string topic)
        {
            _handlers.Remove(topic);
            Console.WriteLine($"[SUBSCRIBER UNREGISTERED] Topic: {topic}");
            return Task.CompletedTask;
        }

        public async Task PublishToSubscribersAsync<TEvent>(string topic, TEvent @event) where TEvent : DomainEvent
        {
            if (_handlers.TryGetValue(topic, out var handlers))
            {
                foreach (var handler in handlers)
                {
                    if (handler is Func<TEvent, Task> typedHandler)
                    {
                        await typedHandler(@event);
                    }
                }
            }
        }
    }
}
