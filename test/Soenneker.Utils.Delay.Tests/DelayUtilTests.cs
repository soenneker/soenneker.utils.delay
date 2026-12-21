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

    [Test]
    public async Task Already_canceled_delays_preserve_the_token()
    {
        using var source = new CancellationTokenSource();
        await source.CancelAsync();
        foreach (TimeSpan delay in new[] { TimeSpan.Zero, TimeSpan.FromSeconds(1), TimeSpan.MaxValue })
        {
            ValueTask task = DelayUtil.Delay(delay, cancellationToken: source.Token);
            if (!task.IsCanceled)
                throw new InvalidOperationException("Expected synchronous cancellation.");

            try
            {
                await task;
            }
            catch (OperationCanceledException ex) when (ex.CancellationToken == source.Token)
            {
                continue;
            }

            throw new InvalidOperationException("Expected the original token.");
        }
    }
}
