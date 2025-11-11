using System.Threading.Tasks;

namespace BettingSystem.Application.CQRS
{
    /// <summary>
    /// Base interface for commands.
    /// Commands represent actions that should be performed on the system.
    /// </summary>
    public interface ICommand
    {
    }

    /// <summary>
    /// Base interface for command handlers.
    /// </summary>
    public interface ICommandHandler<in TCommand> where TCommand : ICommand
    {
        Task HandleAsync(TCommand command);
    }
}
