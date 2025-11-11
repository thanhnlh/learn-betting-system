using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BettingSystem.Application.CQRS
{
    /// <summary>
    /// Simple mediator pattern implementation for dispatching commands and queries.
    /// In production, consider using MediatR library.
    /// </summary>
    public interface IMediator
    {
        Task SendAsync<TCommand>(TCommand command) where TCommand : ICommand;
        Task<TResult> SendAsync<TQuery, TResult>(TQuery query) where TQuery : IQuery<TResult>;
    }

    public class SimpleMediator : IMediator
    {
        private readonly Dictionary<Type, object> _handlers = new();

        public void RegisterCommandHandler<TCommand>(ICommandHandler<TCommand> handler) where TCommand : ICommand
        {
            _handlers[typeof(TCommand)] = handler;
        }

        public void RegisterQueryHandler<TQuery, TResult>(IQueryHandler<TQuery, TResult> handler) where TQuery : IQuery<TResult>
        {
            _handlers[typeof(TQuery)] = handler;
        }

        public Task SendAsync<TCommand>(TCommand command) where TCommand : ICommand
        {
            var handlerType = typeof(ICommandHandler<>).MakeGenericType(typeof(TCommand));
            if (!_handlers.TryGetValue(typeof(TCommand), out var handler))
            {
                throw new InvalidOperationException($"No handler registered for command {typeof(TCommand).Name}");
            }

            var method = handlerType.GetMethod("HandleAsync");
            return (Task)method?.Invoke(handler, new object[] { command })!;
        }

        public async Task<TResult> SendAsync<TQuery, TResult>(TQuery query) where TQuery : IQuery<TResult>
        {
            var handlerType = typeof(IQueryHandler<,>).MakeGenericType(typeof(TQuery), typeof(TResult));
            if (!_handlers.TryGetValue(typeof(TQuery), out var handler))
            {
                throw new InvalidOperationException($"No handler registered for query {typeof(TQuery).Name}");
            }

            var method = handlerType.GetMethod("HandleAsync");
            var task = (Task<TResult>)method?.Invoke(handler, new object[] { query })!;
            return await task;
        }
    }
}
