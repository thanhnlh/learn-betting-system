using System;
using System.Threading.Tasks;
using BettingSystem.Application.CQRS;
using BettingSystem.Domain.Events;
using BettingSystem.Domain.Aggregates.Sportsbooks;
using BettingSystem.Domain.Aggregates.OddsEngine;
using BettingSystem.Infrastructure.Messaging;

namespace BettingSystem.Application.Commands
{
    /// <summary>
    /// Command handlers for Sportsbooks and Odds Engine with Kafka event publishing.
    /// </summary>

    public class CreateSportbookCommandHandler : ICommandHandler<CreateSportbookCommand>
    {
        private readonly IEventStore _eventStore;
        private readonly IEventPublisher _eventPublisher;

        public CreateSportbookCommandHandler(IEventStore eventStore, IEventPublisher eventPublisher)
        {
            _eventStore = eventStore;
            _eventPublisher = eventPublisher;
        }

        public async Task HandleAsync(CreateSportbookCommand command)
        {
            var sportsbook = Sportsbook.CreateNew(command.SportbookId, command.Name, command.Country);

            foreach (var @event in sportsbook.GetUncommittedEvents())
            {
                await _eventStore.AppendEventAsync(sportsbook.Id, @event);
                await _eventPublisher.PublishAsync(@event, KafkaTopics.SPORTSBOOK_EVENTS);
            }

            sportsbook.ClearUncommittedEvents();
        }
    }

    public class PlaceBetCommandHandler : ICommandHandler<PlaceBetCommand>
    {
        private readonly IEventStore _eventStore;
        private readonly IEventPublisher _eventPublisher;

        public PlaceBetCommandHandler(IEventStore eventStore, IEventPublisher eventPublisher)
        {
            _eventStore = eventStore;
            _eventPublisher = eventPublisher;
        }

        public async Task HandleAsync(PlaceBetCommand command)
        {
            var events = await _eventStore.GetEventsAsync(command.SportbookId);
            var sportsbook = new Sportsbook();
            sportsbook.LoadFromHistory(events);

            sportsbook.PlaceBet(command.BetId, command.AccountId, command.EventKey,
                command.Selection, command.Odds, command.StakeAmount);

            foreach (var @event in sportsbook.GetUncommittedEvents())
            {
                await _eventStore.AppendEventAsync(sportsbook.Id, @event);

                // Publish to appropriate topic based on event type
                var topic = @event switch
                {
                    BetPlacedEvent => KafkaTopics.BET_PLACED,
                    SportbookLiabilityUpdatedEvent => KafkaTopics.LIABILITY_UPDATES,
                    _ => KafkaTopics.SPORTSBOOK_EVENTS
                };

                await _eventPublisher.PublishAsync(@event, topic);
            }

            sportsbook.ClearUncommittedEvents();
        }
    }

    public class CreateOddsMarketCommandHandler : ICommandHandler<CreateOddsMarketCommand>
    {
        private readonly IEventStore _eventStore;
        private readonly IEventPublisher _eventPublisher;

        public CreateOddsMarketCommandHandler(IEventStore eventStore, IEventPublisher eventPublisher)
        {
            _eventStore = eventStore;
            _eventPublisher = eventPublisher;
        }

        public async Task HandleAsync(CreateOddsMarketCommand command)
        {
            var market = OddsMarket.CreateNew(command.MarketId, command.EventKey, command.Sport, command.EventTime);

            foreach (var @event in market.GetUncommittedEvents())
            {
                await _eventStore.AppendEventAsync(market.Id, @event);
                await _eventPublisher.PublishAsync(@event, KafkaTopics.ODDS_UPDATES);
            }

            market.ClearUncommittedEvents();
        }
    }

    public class UpdateOddsCommandHandler : ICommandHandler<UpdateOddsCommand>
    {
        private readonly IEventStore _eventStore;
        private readonly IEventPublisher _eventPublisher;

        public UpdateOddsCommandHandler(IEventStore eventStore, IEventPublisher eventPublisher)
        {
            _eventStore = eventStore;
            _eventPublisher = eventPublisher;
        }

        public async Task HandleAsync(UpdateOddsCommand command)
        {
            var events = await _eventStore.GetEventsAsync(command.MarketId);
            var market = new OddsMarket();
            market.LoadFromHistory(events);

            market.UpdateOdds(command.Selection, command.OldOdds, command.NewOdds,
                command.BackVolume, command.LayVolume);

            foreach (var @event in market.GetUncommittedEvents())
            {
                await _eventStore.AppendEventAsync(market.Id, @event);
                await _eventPublisher.PublishAsync(@event, KafkaTopics.ODDS_UPDATES);
            }

            market.ClearUncommittedEvents();
        }
    }

    public class SuspendMarketCommandHandler : ICommandHandler<SuspendMarketCommand>
    {
        private readonly IEventStore _eventStore;
        private readonly IEventPublisher _eventPublisher;

        public SuspendMarketCommandHandler(IEventStore eventStore, IEventPublisher eventPublisher)
        {
            _eventStore = eventStore;
            _eventPublisher = eventPublisher;
        }

        public async Task HandleAsync(SuspendMarketCommand command)
        {
            var events = await _eventStore.GetEventsAsync(command.MarketId);
            var market = new OddsMarket();
            market.LoadFromHistory(events);

            market.SuspendMarket(command.Reason);

            foreach (var @event in market.GetUncommittedEvents())
            {
                await _eventStore.AppendEventAsync(market.Id, @event);
                await _eventPublisher.PublishAsync(@event, KafkaTopics.ODDS_UPDATES);
            }

            market.ClearUncommittedEvents();
        }
    }
}
