using System;
using System.ComponentModel;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace CircleGame.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DispatcherTimer _showTimer;
        private readonly DispatcherTimer _hideTimer;
        private readonly Random _random = new();
        private UdpClient? _udpClient;
        private CancellationTokenSource? _udpCts;
        private Task? _udpTask;
        private double _canvasWidth;
        private double _canvasHeight;

        private double _diameter = 70;
        private int _displayDelay = 1000;
        private int _score;
        private double _ellipseLeft;
        private double _ellipseTop;
        private Visibility _circleVisibility = Visibility.Collapsed;

        public double Diameter
        {
            get => _diameter;
            set { _diameter = value; OnPropertyChanged(); OnPropertyChanged(nameof(WindowTitle)); }
        }

        public int DisplayDelay
        {
            get => _displayDelay;
            set { _displayDelay = value; OnPropertyChanged(); OnPropertyChanged(nameof(WindowTitle)); }
        }

        public int Score
        {
            get => _score;
            set { _score = value; OnPropertyChanged(); OnPropertyChanged(nameof(WindowTitle)); }
        }

        public double EllipseLeft
        {
            get => _ellipseLeft;
            set { _ellipseLeft = value; OnPropertyChanged(); }
        }

        public double EllipseTop
        {
            get => _ellipseTop;
            set { _ellipseTop = value; OnPropertyChanged(); }
        }

        public Visibility CircleVisibility
        {
            get => _circleVisibility;
            set { _circleVisibility = value; OnPropertyChanged(); }
        }

        public string WindowTitle => $"Circle Game | D:{Diameter:F0}px | Delay:{DisplayDelay}ms | Score:{Score}";

        public ICommand StartCommand { get; }
        public ICommand StopCommand { get; }
        public ICommand ClickCommand { get; }

        public MainViewModel()
        {
            _showTimer = new DispatcherTimer(DispatcherPriority.Normal, Application.Current.Dispatcher);
            _showTimer.Tick += OnShowTimerTick;

            _hideTimer = new DispatcherTimer(DispatcherPriority.Normal, Application.Current.Dispatcher);
            _hideTimer.Tick += OnHideTimerTick;
            _hideTimer.Interval = TimeSpan.FromSeconds(1);

            StartCommand = new RelayCommand(_ => Start());
            StopCommand = new RelayCommand(_ => Stop());
            ClickCommand = new RelayCommand(_ => OnCircleClick());
        }

        public void SetCanvasSize(double width, double height)
        {
            _canvasWidth = width;
            _canvasHeight = height;
        }

        private void Start()
        {
            if (_showTimer.IsEnabled) return;
            StartUdpListener();
            ShowCircle();
            _showTimer.Interval = TimeSpan.FromMilliseconds(DisplayDelay);
            _showTimer.Start();
        }

        private void Stop()
        {
            _showTimer.Stop();
            _hideTimer.Stop();
            CircleVisibility = Visibility.Collapsed;
            _udpCts?.Cancel();
            try { _udpClient?.Close(); } catch { }
        }

        private void ShowCircle()
        {
            if (_canvasWidth <= 0 || _canvasHeight <= 0) return;
            EllipseLeft = _random.NextDouble() * Math.Max(1, _canvasWidth - Diameter);
            EllipseTop = _random.NextDouble() * Math.Max(1, _canvasHeight - Diameter);
            CircleVisibility = Visibility.Visible;
        }

        private void HideCircle()
        {
            CircleVisibility = Visibility.Collapsed;
        }

        private void OnShowTimerTick(object? sender, EventArgs e)
        {
            _showTimer.Stop();
            HideCircle();
            _hideTimer.Start();
        }

        private void OnHideTimerTick(object? sender, EventArgs e)
        {
            _hideTimer.Stop();
            ShowCircle();
            _showTimer.Interval = TimeSpan.FromMilliseconds(DisplayDelay);
            _showTimer.Start();
        }

        private void OnCircleClick()
        {
            Score++;
            if (Diameter > 40)
            {
                Diameter -= 1;
                if (DisplayDelay > 100)
                    DisplayDelay -= 10;
            }
            if (_showTimer.IsEnabled)
                _showTimer.Interval = TimeSpan.FromMilliseconds(DisplayDelay);
        }

        private void StartUdpListener()
        {
            _udpCts = new CancellationTokenSource();
            _udpTask = Task.Run(async () =>
            {
                try
                {
                    _udpClient = new UdpClient(5001);
                    while (!_udpCts.Token.IsCancellationRequested)
                    {
                        try
                        {
                            var result = await _udpClient.ReceiveAsync();
                            string str = Encoding.UTF8.GetString(result.Buffer);
                            if (int.TryParse(str, out int delay))
                            {
                                Application.Current.Dispatcher.Invoke(() =>
                                {
                                    DisplayDelay = Math.Clamp(delay, 100, 1000);
                                    if (_showTimer.IsEnabled)
                                        _showTimer.Interval = TimeSpan.FromMilliseconds(DisplayDelay);
                                });
                            }
                        }
                        catch (ObjectDisposedException) { break; }
                        catch (SocketException) when (_udpCts.Token.IsCancellationRequested) { break; }
                    }
                }
                catch (SocketException ex)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                        MessageBox.Show($"UDP Socket Error: {ex.Message}\nPort 5001 may be in use.",
                            "Network Error", MessageBoxButton.OK, MessageBoxImage.Warning));
                }
                catch (Exception ex)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                        MessageBox.Show($"UDP Error: {ex.Message}",
                            "Error", MessageBoxButton.OK, MessageBoxImage.Error));
                }
                finally
                {
                    _udpClient?.Dispose();
                    _udpClient = null;
                }
            });
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
