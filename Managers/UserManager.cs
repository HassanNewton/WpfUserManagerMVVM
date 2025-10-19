using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using WpfUserManagerMVVM.Models;

namespace WpfUserManagerMVVM.Managers
{
    public class UserManager : INotifyPropertyChanged
    {
        private User _currentUser;
        private List<User> _users;

        public UserManager()
        {
            _users = new List<User>();
            SeedDefaultUsers();
        }

        public User CurrentUser
        {
            get { return _currentUser; }
            private set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
                OnPropertyChanged(nameof(IsAuthenticated));
            }
        }

        public bool IsAuthenticated => CurrentUser != null;

        private void SeedDefaultUsers()
        {
            _users.Add(new User { Username = "admin", Password = "password", DisplayName = "Administrator", Role = "Admin" });
            _users.Add(new User { Username = "user", Password = "password", DisplayName = "Regular User", Role = "User" });
        }

        public bool Login(string username, string password)
        {
            foreach (var u in _users)
            {
                if (string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase)
                    && u.Password == password)
                {
                    CurrentUser = u;
                    return true;
                }
            }
            return false;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
