using System.Diagnostics;
using CommonModels;

namespace LongOperationLib;

public class LongOperation
{
    
    // Simulates a long operation, reporting progress and supporting cancellation.
    public async Task RunAlgoAsync(IProgress<ProgressInfo> progress, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;
        for (int i = 1; i <= 100; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Delay(50, cancellationToken); // Simulate work
            Trace.WriteLine($"Performing Step {i}");

            TimeSpan elapsed = DateTime.UtcNow - startTime;
            TimeSpan? eta = null;
            if (i > 0) 
            {
                double percent = i / 100.0;
                var totalEstimated = TimeSpan.FromTicks((long)(elapsed.Ticks / percent));
                eta = totalEstimated - elapsed;
            }

            progress?.Report(new ProgressInfo
            {
                Percent = i,
                EstimatedTimeRemaining = eta
            });
        }
    }
}