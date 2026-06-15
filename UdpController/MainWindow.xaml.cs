using System.Windows;
using UdpController.ViewModels;

namespace UdpController
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new ControllerViewModel();
        }
    }
}
