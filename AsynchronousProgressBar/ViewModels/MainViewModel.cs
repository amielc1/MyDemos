using AsynchronousProgressBar.Views;
using CommonModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LongOperationLib;

namespace AsynchronousProgressBar.ViewModels;

public partial class MainViewModel : ObservableObject
{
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
            DataContext = this // or a new ProgressViewModel if you separate concerns
        };
        progressWindow.Show();
        var longOp = new LongOperation();

        try
        {
            await longOp.RunAlgoAsync(progress, _cts.Token);
            ProgressText = "Completed!";
            progressWindow.Close();
        }
        catch (OperationCanceledException)
        {
            ProgressText = "Aborted!";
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