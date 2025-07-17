    using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace AsynchronousProgressBar
{
    public partial class MainWindow : Window
    {
        private CancellationTokenSource _cts;

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartButton.IsEnabled = false;
            AbortButton.IsEnabled = true;
            ProgressBar.Value = 0;
            ProgressText.Text = "";

            _cts = new CancellationTokenSource();

            var progress = new Progress<(int percent, TimeSpan? eta)>(tuple =>
            {
                ProgressBar.Value = tuple.percent;
                ProgressText.Text = $"Progress: {tuple.percent}%";
                if (tuple.eta.HasValue)
                {
                    ProgressText.Text += $" | ETA: {tuple.eta.Value:mm\\:ss}";
                }
            });

            try
            {
                await RunLongTaskAsync(progress, _cts.Token);
                ProgressText.Text = "Completed!";
            }
            catch (OperationCanceledException)
            {
                ProgressText.Text = "Aborted!";
            }
            finally
            {
                StartButton.IsEnabled = true;
                AbortButton.IsEnabled = false;
            }
        }

        private void AbortButton_Click(object sender, RoutedEventArgs e)
        {
            _cts?.Cancel();
        }

        private async Task RunLongTaskAsync(IProgress<(int, TimeSpan?)> progress, CancellationToken token)
        {
            const int totalSteps = 100;
            var stopwatch = Stopwatch.StartNew();

            for (int i = 1; i <= totalSteps; i++)
            {
                token.ThrowIfCancellationRequested();

                await Task.Delay(50, token); // Simulate work

                var percent = i;
                TimeSpan? eta = null;
                if (i > 1)
                {
                    var elapsed = stopwatch.Elapsed;
                    var estimatedTotal = TimeSpan.FromMilliseconds(elapsed.TotalMilliseconds / i * totalSteps);
                    eta = estimatedTotal - elapsed;
                }

                progress.Report((percent, eta));
            }
        }
    }
}