using System.Windows;
using System.Windows.Input;
using CircleGame.ViewModels;

namespace CircleGame
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateCanvasSize();
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateCanvasSize();
        }

        private void UpdateCanvasSize()
        {
            if (DataContext is MainViewModel vm)
                vm.SetCanvasSize(GameCanvas.ActualWidth, GameCanvas.ActualHeight);
        }

        private void Ellipse_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (DataContext is MainViewModel vm)
                vm.ClickCommand.Execute(null);
        }
    }
}
