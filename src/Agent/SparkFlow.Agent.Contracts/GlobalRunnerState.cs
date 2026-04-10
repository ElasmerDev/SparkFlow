namespace SparkFlow.Agent.Contracts;

public enum GlobalRunnerState
{
    Idle,
    Running,
    Paused,
    Stopping,
    Faulted,
    Unavailable
}
