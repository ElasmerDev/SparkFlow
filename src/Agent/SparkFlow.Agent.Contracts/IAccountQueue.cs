namespace SparkFlow.Agent.Contracts;

public interface IAccountQueue
{
    void Rebuild(IEnumerable<IAccountState> allAccounts);

    IAccountState? Next();

    IAccountState? Peek();

    void Reset();

    int Count { get; }
    int Remaining { get; }

    IReadOnlyList<IAccountState> Snapshot();
}
