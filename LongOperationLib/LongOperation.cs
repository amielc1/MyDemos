using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace LongOperationLib
{
    public class LongOperation
    {
        // Simulates a long operation, reporting progress and supporting cancellation.
        public async Task RunAsync(IProgress<int> progress, CancellationToken cancellationToken)
        {
            for (int i = 1; i <= 100; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Delay(500, cancellationToken); // Simulate work
                Trace.WriteLine($"Performing Step {i}");
                progress?.Report(i);
            }
        }
    }
}