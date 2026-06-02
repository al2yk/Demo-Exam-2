using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExApp.ViewModels
{
    public partial class AuthViewModel : ViewModelBase
    {
        [ObservableProperty] string error = " ";
        [ObservableProperty] string login = "94d5ous@gmail.com";
        [ObservableProperty] string password = "uzWC67";
        [ObservableProperty] User current;

        [RelayCommand]
        public void Enter()
        {
            Current = db.Users.FirstOrDefault(x => x.Login == login && x.Password == Password);
            if (Current == null)
            {
                Error = "Неверные данные";
            }
            else
            {
                MainWindowViewModel.Instance.currentUser = Current;
                MainWindowViewModel.Instance.PageSwitcher = new UserViewModel();
            }
        }
        [RelayCommand]
        public void EnterAsGuest()
        {
            MainWindowViewModel.Instance.PageSwitcher = new UserViewModel();
        }
    }
}
