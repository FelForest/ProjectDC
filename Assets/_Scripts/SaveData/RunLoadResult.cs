public enum RunLoadStatus
{
    NotFound,
    Success,
    EmptyFile,
    InvalidJson,
    VersionMismatch,
    InvalidData,
    MissingGameData,
    ModuleSlotMismatch,
    UnknownRoom,
    InvalidMapProgress,
    UnsupportedReward,
    ReadFailed,
    SetupFailed,
    BattleFailed
}

public readonly struct RunLoadResult
{
    public RunLoadStatus Status { get; }
    public RunSaveData Data { get; }

    public RunLoadResult(RunLoadStatus status, RunSaveData data = null)
    {
        Status = status;
        Data = status == RunLoadStatus.Success ? data : null;
    }
}

public sealed class RunRestoreException : System.Exception
{
    public RunLoadStatus Status { get; }

    public RunRestoreException(RunLoadStatus status) : base(status.ToString())
    {
        Status = status;
    }
}
