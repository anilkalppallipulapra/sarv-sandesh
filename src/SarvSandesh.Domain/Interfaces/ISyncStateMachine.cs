namespace SarvSandesh.Domain.Interfaces;

public interface ISyncStateMachine<TState, TInput>
    where TState : notnull
    where TInput : notnull
{
    TState CurrentState { get; }

    ValueTask<TState> TransitionAsync(TInput input, CancellationToken cancellationToken = default);

    IAsyncEnumerable<TState> ReplayAsync(CancellationToken cancellationToken = default);
}
