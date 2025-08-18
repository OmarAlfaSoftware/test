public class EventMessenger
{
    private static readonly Lazy<EventMessenger> _instance = new(() => new EventMessenger());
    public static EventMessenger Instance => _instance.Value;

    public event EventHandler SyncCompleted;

    public void RaiseSyncCompleted()
    {
        SyncCompleted?.Invoke(this, EventArgs.Empty);
    }
}