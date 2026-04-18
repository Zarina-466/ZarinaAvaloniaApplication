using ZarinaAvaloniaApplication.Services;

namespace ZarinaAvaloniaApplication.Tests;

public class LastModifiedServiceTests
{
    [Fact]
    public void ResolveNextTimestamp_ShouldReturnNow_WhenNowIsGreaterThanCurrent()
    {
        var current = new DateTime(2026, 4, 18, 10, 0, 0, 0, DateTimeKind.Local);
        var now = current.AddMinutes(3);

        var result = LastModifiedService.ResolveNextTimestamp(current, now);

        Assert.Equal(now, result);
    }

    [Fact]
    public void ResolveNextTimestamp_ShouldAddMillisecond_WhenNowEqualsCurrent()
    {
        var current = new DateTime(2026, 4, 18, 10, 0, 0, 500, DateTimeKind.Local);

        var result = LastModifiedService.ResolveNextTimestamp(current, current);

        Assert.Equal(current.AddMilliseconds(1), result);
    }

    [Fact]
    public void ResolveNextTimestamp_ShouldAddMillisecond_WhenNowIsLessThanCurrent()
    {
        var current = new DateTime(2026, 4, 18, 10, 0, 0, 500, DateTimeKind.Local);
        var now = current.AddSeconds(-10);

        var result = LastModifiedService.ResolveNextTimestamp(current, now);

        Assert.Equal(current.AddMilliseconds(1), result);
    }

    [Fact]
    public void ResolveNextTimestamp_ShouldAlwaysBeGreaterThanCurrent()
    {
        var current = new DateTime(2026, 4, 18, 10, 0, 0, 500, DateTimeKind.Local);
        var now = current.AddTicks(-1);

        var result = LastModifiedService.ResolveNextTimestamp(current, now);

        Assert.True(result > current);
    }

    [Fact]
    public void ResolveNextTimestamp_ShouldUseSystemClock_WhenNowNotProvided()
    {
        var current = DateTime.Now.AddSeconds(-5);

        var result = LastModifiedService.ResolveNextTimestamp(current);

        Assert.True(result > current);
    }
}
