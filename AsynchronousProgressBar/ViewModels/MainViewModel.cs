using AsynchronousProgressBar.Views;
using CommonModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LongOperationLib;
using Serilog;

namespace AsynchronousProgressBar.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ILongOperation _longOperation;
    private readonly ILogger _logger;

    public MainViewModel(ILongOperation longOperation, ILogger logger)
    {
        _longOperation = longOperation;
        _logger = logger;
    }

    [ObservableProperty]
    private int progressValue;

    [ObservableProperty]
    private string progressText = "Ready";

    [ObservableProperty]
    private bool isRunning;

    private CancellationTokenSource? _cts;

    [RelayCommand(CanExecute = nameof(CanStart))]
    private async Task StartAsync()
    {
        IsRunning = true;
        ProgressValue = 0;
        ProgressText = "Starting...";
        _cts = new CancellationTokenSource();

        _logger.Information("Starting operation");

        var progress = new Progress<ProgressInfo>(info =>
        {
            ProgressValue = info.Percent;
            if (info.EstimatedTimeRemaining.HasValue)
            {
                ProgressText = $"Progress: {info.Percent}% | ETA: {info.EstimatedTimeRemaining.Value:mm\\:ss} left";
            }
            else
            {
                ProgressText = $"Progress: {info.Percent}%";
            }
        });

        var progressWindow = new ProgressWindow
        {
            DataContext = this
        };
        progressWindow.Show();

        try
        {
            await _longOperation.RunAlgoAsync(progress, _cts.Token);
            ProgressText = "Completed!";
            _logger.Information("Operation completed successfully");
            progressWindow.Close();
        }
        catch (OperationCanceledException)
        {
            ProgressText = "Aborted!";
            _logger.Information("Operation was cancelled by user");
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Operation failed");
            ProgressText = "Error occurred!";
        }
        finally
        {
            IsRunning = false;
            StartCommand.NotifyCanExecuteChanged();
            AbortCommand.NotifyCanExecuteChanged();
        }
    }

    [RelayCommand(CanExecute = nameof(CanAbort))]
    private void Abort()
    {
        _logger.Information("Operation abort requested");
        _cts?.Cancel();
    }

    private bool CanStart() => !IsRunning;
    private bool CanAbort() => IsRunning;

    partial void OnIsRunningChanged(bool value)
    {
        StartCommand.NotifyCanExecuteChanged();
        AbortCommand.NotifyCanExecuteChanged();
    }
}