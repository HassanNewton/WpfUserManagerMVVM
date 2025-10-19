using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WpfUserManagerMVVM.Managers;

namespace WpfUserManagerMVVM.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly UserManager _userManager;
        private string _username;
        private string _password;
        private string _error;

        public LoginViewModel(UserManager userManager)
        {
            _userManager = userManager;
            LoginCommand = new RelayCommand(execute => Login(), canExecute => CanLogin());
        }

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); CommandManager.InvalidateRequerySuggested(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); CommandManager.InvalidateRequerySuggested(); }
        }

        public string Error
        {
            get => _error;
            set { _error = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }

        private bool CanLogin() =>
            !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);

        private void Login()
        {
            if (_userManager.Login(Username, Password))
                //    Om inloggningen lyckas:
                //    → "OnLoginSuccess" är ett event
                //    → Invoke "talar" till alla som lyssnar på det eventet (i det här fallet: LoginWindow)
                //    → (this, EventArgs.Empty) skickar med en referens till vem som skickade eventet + tomma eventdata
                OnLoginSuccess?.Invoke(this, System.EventArgs.Empty);
            else
                Error = "Fel användarnamn eller lösenord.";
        }

        // Detta är själva eventet som View (LoginWindow) kan "prenumerera" på
        // När login lyckas, körs alla metoder som är kopplade till detta event.
        public event System.EventHandler OnLoginSuccess;

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
