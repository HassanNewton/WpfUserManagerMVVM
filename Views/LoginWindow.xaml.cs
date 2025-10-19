using System.Windows;
using WpfUserManagerMVVM.Managers;
using WpfUserManagerMVVM.ViewModels;

namespace WpfUserManagerMVVM.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            // Hämta UserManager från App-resurser (global instans)
            var userManager = (UserManager)Application.Current.Resources["UserManager"];

            // Skapa en ny instans av LoginViewModel och sätt den som DataContext
            var vm = new LoginViewModel(userManager);
            DataContext = vm;

            // Här "prenumererar" LoginWindow på OnLoginSuccess-eventet.
            // När ViewModel signalerar att login lyckats:
            //    → DialogResult = true → signalerar till MainWindow att inloggningen gick bra
            //    → Close() → stänger LoginWindow
            vm.OnLoginSuccess += (s, e) =>
            {
                DialogResult = true;
                Close();
            };
            DataContext = vm;
        }

        private void Pwd_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.Password = Pwd.Password;
        }
    }
}
