namespace ZarinaAvaloniaApplication.Services;

public static class LastModifiedService
{
    public static DateTime ResolveNextTimestamp(DateTime currentTimestamp, DateTime? now = null)
    {
        var candidate = now ?? DateTime.Now;
        return candidate <= currentTimestamp
            ? currentTimestamp.AddMilliseconds(1)
            : candidate;
    }
}
