using System.Diagnostics;
using CommonModels;
using Serilog;  

namespace LongOperationLib;

public class LongOperation : ILongOperation
{
    private readonly ILogger _logger;

    public LongOperation(ILogger logger)
    {
        _logger = logger;
    }
    
    public async Task RunAlgoAsync(IProgress<ProgressInfo> progress, CancellationToken cancellationToken)
    {
        _logger.Information("Starting long operation");
        var startTime = DateTime.UtcNow;
        
        try 
        {
            for (int i = 1; i <= 100; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Delay(50, cancellationToken);
                
                _logger.Debug("Performing Step {StepNumber}", i);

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
            
            _logger.Information("Long operation completed successfully");
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error during long operation");
            throw;
        }
    }
}

public interface ILongOperation
{
    Task RunAlgoAsync(IProgress<ProgressInfo> progress, CancellationToken cancellationToken);
}