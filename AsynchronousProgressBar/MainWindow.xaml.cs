using LongOperationLib;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace AsynchronousProgressBar
{
    public partial class MainWindow : Window
    {
        private CancellationTokenSource? _cts;

        public MainWindow()
        {
                InitializeComponent();
        }

        private async void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartButton.IsEnabled = false;
            AbortButton.IsEnabled = true;
            ProgressBar.Value = 0;
            ProgressText.Text = "Starting...";

            _cts = new CancellationTokenSource();
            var progress = new Progress<int>(value =>
            {
                ProgressBar.Value = value;
                ProgressText.Text = $"Progress: {value}%";
            });

            var longOp = new LongOperation();

            try
            {
                await longOp.RunAsync(progress, _cts.Token);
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
    }
}