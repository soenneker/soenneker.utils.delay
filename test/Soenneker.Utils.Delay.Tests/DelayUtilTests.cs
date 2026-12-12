using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Utils.Delay.Tests;

public class DelayUtilTests
{
    [Test]
    public async Task Long_delays_remain_cancelable()
    {
        using var source = new CancellationTokenSource();
        TimeSpan duration = TimeSpan.FromDays(100);
        ValueTask seconds = DelayUtil.DelaySeconds(duration.TotalSeconds, cancellationToken: source.Token);
        ValueTask until = DelayUtil.DelayUntil(DateTimeOffset.UtcNow.Add(duration), cancellationToken: source.Token);
        await source.CancelAsync();
        await Assert.That(async () => await seconds).Throws<OperationCanceledException>();
        await Assert.That(async () => await until).Throws<OperationCanceledException>();
    }
}
