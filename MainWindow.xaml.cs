using System.Windows;
using WpfUserManagerMVVM.Managers;
using WpfUserManagerMVVM.ViewModels;

namespace WpfUserManagerMVVM
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var userManager = (UserManager)Application.Current.Resources["UserManager"];
            DataContext = new MainViewModel(userManager);
        }
    }
}
