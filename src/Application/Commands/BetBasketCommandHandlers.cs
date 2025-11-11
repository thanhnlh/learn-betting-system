using System;
using System.Threading.Tasks;
using BettingSystem.Application.CQRS;
using BettingSystem.Domain.Events;
using BettingSystem.Domain.Aggregates.BetBasket;
using BettingSystem.Infrastructure.Messaging;
using BettingSystem.Infrastructure.RateLimiting;

namespace BettingSystem.Application.Commands
{
    /// <summary>
    /// Command handlers for BetBasket with Token Bucket rate limiting
    /// </summary>

    public class CreateBetBasketCommandHandler : ICommandHandler<CreateBetBasketCommand>
    {
        private readonly IEventStore _eventStore;
        private readonly IEventPublisher _eventPublisher;

        public CreateBetBasketCommandHandler(IEventStore eventStore, IEventPublisher eventPublisher)
        {
            _eventStore = eventStore;
            _eventPublisher = eventPublisher;
        }

        public async Task HandleAsync(CreateBetBasketCommand command)
        {
            var basket = BetBasketAggregate.CreateNew(command.BasketId, command.AccountId);

            foreach (var @event in basket.GetUncommittedEvents())
            {
                await _eventStore.AppendEventAsync(basket.Id, @event);
                await _eventPublisher.PublishAsync(@event, KafkaTopics.BET_BASKET_CREATED);
            }

            basket.ClearUncommittedEvents();
        }
    }

    public class AddBetToBasketCommandHandler : ICommandHandler<AddBetToBasketCommand>
    {
        private readonly IEventStore _eventStore;
        private readonly IEventPublisher _eventPublisher;
        private readonly ITokenBucketManager _tokenBucketManager;
        private readonly BetBasketRateLimitConfig _rateLimitConfig;

        public AddBetToBasketCommandHandler(IEventStore eventStore, IEventPublisher eventPublisher,
            ITokenBucketManager tokenBucketManager, BetBasketRateLimitConfig rateLimitConfig)
        {
            _eventStore = eventStore;
            _eventPublisher = eventPublisher;
            _tokenBucketManager = tokenBucketManager;
            _rateLimitConfig = rateLimitConfig;
        }

        public async Task HandleAsync(AddBetToBasketCommand command)
        {
            // Check rate limit
            if (!_tokenBucketManager.TryConsumeToken(command.BasketId, _rateLimitConfig.AddBetTokenCost))
            {
                var availableTokens = _tokenBucketManager.GetAvailableTokens(command.BasketId);
                throw new InvalidOperationException(
                    $"Rate limit exceeded. Required: {_rateLimitConfig.AddBetTokenCost} tokens, " +
                    $"Available: {availableTokens}");
            }

            var events = await _eventStore.GetEventsAsync(command.BasketId);
            var basket = new BetBasketAggregate();
            basket.LoadFromHistory(events);

            basket.AddBet(command.BetId, command.EventKey, command.Selection,
                command.Odds, command.StakeAmount, command.BetType);

            foreach (var @event in basket.GetUncommittedEvents())
            {
                await _eventStore.AppendEventAsync(basket.Id, @event);
                await _eventPublisher.PublishAsync(@event, KafkaTopics.BET_BASKET_UPDATED);
            }

            basket.ClearUncommittedEvents();
        }
    }

    public class RemoveBetFromBasketCommandHandler : ICommandHandler<RemoveBetFromBasketCommand>
    {
        private readonly IEventStore _eventStore;
        private readonly IEventPublisher _eventPublisher;
        private readonly ITokenBucketManager _tokenBucketManager;
        private readonly BetBasketRateLimitConfig _rateLimitConfig;

        public RemoveBetFromBasketCommandHandler(IEventStore eventStore, IEventPublisher eventPublisher,
            ITokenBucketManager tokenBucketManager, BetBasketRateLimitConfig rateLimitConfig)
        {
            _eventStore = eventStore;
            _eventPublisher = eventPublisher;
            _tokenBucketManager = tokenBucketManager;
            _rateLimitConfig = rateLimitConfig;
        }

        public async Task HandleAsync(RemoveBetFromBasketCommand command)
        {
            // Check rate limit
            if (!_tokenBucketManager.TryConsumeToken(command.BasketId, _rateLimitConfig.RemoveBetTokenCost))
            {
                var availableTokens = _tokenBucketManager.GetAvailableTokens(command.BasketId);
                throw new InvalidOperationException(
                    $"Rate limit exceeded. Required: {_rateLimitConfig.RemoveBetTokenCost} tokens, " +
                    $"Available: {availableTokens}");
            }

            var events = await _eventStore.GetEventsAsync(command.BasketId);
            var basket = new BetBasketAggregate();
            basket.LoadFromHistory(events);

            basket.RemoveBet(command.BetId);

            foreach (var @event in basket.GetUncommittedEvents())
            {
                await _eventStore.AppendEventAsync(basket.Id, @event);
                await _eventPublisher.PublishAsync(@event, KafkaTopics.BET_BASKET_UPDATED);
            }

            basket.ClearUncommittedEvents();
        }
    }

    public class ClearBasketCommandHandler : ICommandHandler<ClearBasketCommand>
    {
        private readonly IEventStore _eventStore;
        private readonly IEventPublisher _eventPublisher;

        public ClearBasketCommandHandler(IEventStore eventStore, IEventPublisher eventPublisher)
        {
            _eventStore = eventStore;
            _eventPublisher = eventPublisher;
        }

        public async Task HandleAsync(ClearBasketCommand command)
        {
            var events = await _eventStore.GetEventsAsync(command.BasketId);
            var basket = new BetBasketAggregate();
            basket.LoadFromHistory(events);

            basket.ClearBasket();

            foreach (var @event in basket.GetUncommittedEvents())
            {
                await _eventStore.AppendEventAsync(basket.Id, @event);
                await _eventPublisher.PublishAsync(@event, KafkaTopics.BET_BASKET_UPDATED);
            }

            basket.ClearUncommittedEvents();
        }
    }

    public class SubmitBasketCommandHandler : ICommandHandler<SubmitBasketCommand>
    {
        private readonly IEventStore _eventStore;
        private readonly IEventPublisher _eventPublisher;
        private readonly ITokenBucketManager _tokenBucketManager;
        private readonly BetBasketRateLimitConfig _rateLimitConfig;

        public SubmitBasketCommandHandler(IEventStore eventStore, IEventPublisher eventPublisher,
            ITokenBucketManager tokenBucketManager, BetBasketRateLimitConfig rateLimitConfig)
        {
            _eventStore = eventStore;
            _eventPublisher = eventPublisher;
            _tokenBucketManager = tokenBucketManager;
            _rateLimitConfig = rateLimitConfig;
        }

        public async Task HandleAsync(SubmitBasketCommand command)
        {
            // Check rate limit - submitting basket is more expensive
            if (!_tokenBucketManager.TryConsumeToken(command.BasketId, _rateLimitConfig.PlaceBasketTokenCost))
            {
                var availableTokens = _tokenBucketManager.GetAvailableTokens(command.BasketId);
                throw new InvalidOperationException(
                    $"Rate limit exceeded. Required: {_rateLimitConfig.PlaceBasketTokenCost} tokens, " +
                    $"Available: {availableTokens}");
            }

            var events = await _eventStore.GetEventsAsync(command.BasketId);
            var basket = new BetBasketAggregate();
            basket.LoadFromHistory(events);

            basket.SubmitBasket();

            foreach (var @event in basket.GetUncommittedEvents())
            {
                await _eventStore.AppendEventAsync(basket.Id, @event);
                await _eventPublisher.PublishAsync(@event, KafkaTopics.BET_BASKET_SUBMITTED);
            }

            basket.ClearUncommittedEvents();
        }
    }
}
