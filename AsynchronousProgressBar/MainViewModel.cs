using LongOperationLib;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace AsynchronousProgressBar
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private int _progressValue;
        private string _progressText = "Ready";
        private bool _isRunning;
        private CancellationTokenSource? _cts;

        public int ProgressValue
        {
            get => _progressValue;
            set { _progressValue = value; OnPropertyChanged(); }
        }

        public string ProgressText
        {
            get => _progressText;
            set { _progressText = value; OnPropertyChanged(); }
        }

        public bool IsRunning
        {
            get => _isRunning;
            set { _isRunning = value; OnPropertyChanged(); }
        }

        public ICommand StartCommand { get; }
        public ICommand AbortCommand { get; }

        public MainViewModel()
        {
            StartCommand = new RelayCommand(async _ => await StartAsync(), _ => !IsRunning);
            AbortCommand = new RelayCommand(_ => Abort(), _ => IsRunning);
        }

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
            }
        }

        private void Abort()
        {
            _cts?.Cancel();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    // Simple RelayCommand implementation
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;

        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object? parameter) => _execute(parameter);
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value!;
            remove => CommandManager.RequerySuggested -= value!;
        }
    }
}