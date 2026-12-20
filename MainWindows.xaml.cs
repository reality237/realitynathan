using System.Windows;
using WpfApp1.View;
using WpfApp1.ViewModel;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private readonly MainWindowViewModel _mainVM = new MainWindowViewModel();

        public MainWindow()
        {
            InitializeComponent(); // Этот метод сгенерируется автоматически, если есть MainWindow.xaml
        }

        private void Employee_OnClick(object sender, RoutedEventArgs e)
        {
            var w = new WindowEmployee(_mainVM.PersonVM);
            w.ShowDialog();
        }

        private void Role_OnClick(object sender, RoutedEventArgs e)
        {
            var w = new WindowRole(_mainVM.RoleVM);
            w.ShowDialog();
        }
    }
}