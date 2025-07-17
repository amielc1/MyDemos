using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LongOperationLib;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AsynchronousProgressBar
{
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

            var progress = new Progress<int>(value =>
            {
                ProgressValue = value;
                ProgressText = $"Progress: {value}%";
            });

            var longOp = new LongOperation();

            try
            {
                await longOp.RunAsync(progress, _cts.Token);
                ProgressText = "Completed!";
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
}