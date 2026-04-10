namespace SparkFlow.Agent.Contracts;

public interface IAccountState
{
    string InstanceId { get; }
    string Name { get; }
    int Order { get; }
    bool Enabled { get; }
    string? AdbSerial { get; }
    string RunnerStateText { get; }
    string AdbStatusText { get; }
    string InstanceStatusText { get; }
    string TutorialStatusText { get; }
    string LastActiveText { get; }
    string LastSnapshotText { get; }

    event Action<IAccountState>? Changed;

    void SetEnabled(bool enabled);
    void SetOrder(int order);
    void SetName(string name);
    void SetAdbSerial(string? serial);
    void SetBadges(
        string? runnerStateText = null,
        string? adbStatusText = null,
        string? instanceStatusText = null,
        string? tutorialStatusText = null);
    void SetLastTexts(string? lastActiveText = null, string? lastSnapshotText = null);
}
