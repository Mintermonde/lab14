using System;
using System.ComponentModel;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace UdpController.ViewModels
{
    public class ControllerViewModel : INotifyPropertyChanged
    {
        private int _delayValue = 500;
        public int DelayValue
        {
            get => _delayValue;
            set { _delayValue = value; OnPropertyChanged(); }
        }

        public ICommand SendCommand { get; }

        public ControllerViewModel()
        {
            SendCommand = new RelayCommand(_ => Send());
        }

        private void Send()
        {
            try
            {
                using var client = new UdpClient();
                byte[] bytes = Encoding.UTF8.GetBytes(DelayValue.ToString());
                client.Send(bytes, bytes.Length, "127.0.0.1", 5001);
            }
            catch (SocketException ex)
            {
                MessageBox.Show($"Socket error: {ex.Message}", "Send Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
