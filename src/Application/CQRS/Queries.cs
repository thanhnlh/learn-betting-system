using System.Threading.Tasks;

namespace BettingSystem.Application.CQRS
{
    /// <summary>
    /// Base interface for queries.
    /// Queries represent requests to read data from the system.
    /// </summary>
    public interface IQuery<out TResult>
    {
    }

    /// <summary>
    /// Base interface for query handlers.
    /// </summary>
    public interface IQueryHandler<in TQuery, TResult> where TQuery : IQuery<TResult>
    {
        Task<TResult> HandleAsync(TQuery query);
    }
}
