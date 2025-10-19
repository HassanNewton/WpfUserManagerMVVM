using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using WpfUserManagerMVVM.Managers;
using WpfUserManagerMVVM.Views;

namespace WpfUserManagerMVVM.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public UserManager UserManager { get; }

        public ICommand LogoutCommand { get; }

        public MainViewModel(UserManager userManager)
        {
            UserManager = userManager;

            // Visa loginfönster om ingen är inloggad
            if (!UserManager.IsAuthenticated)
                ShowLogin();

            // Logout-kommandot kan köras när någon är inloggad
            LogoutCommand = new RelayCommand(
                execute => Logout(),
                canExecute => UserManager.IsAuthenticated
            );
        }

        private void Logout()
        {
            //Logga ut användaren
            UserManager.Logout();

            //Spara referens till gamla MainWindow
            var oldMain = Application.Current.MainWindow;

            //Stäng MainWindow utan att avsluta programmet
            if (oldMain != null)
                oldMain.Close();

            //Visa LoginWindow
            var login = new LoginWindow();
            var result = login.ShowDialog();

            // Om användaren loggar in igen
            if (result == true)
            {
                var newMain = new MainWindow();
                Application.Current.MainWindow = newMain;
                newMain.Show();
            }
            else
            {
                //Avsluta programmet om login avbryts
                Application.Current.Shutdown();
            }

        }

        private void ShowLogin()
        {
            var login = new LoginWindow();
            var result = login.ShowDialog();

            if (result != true)
                Application.Current.Shutdown();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
