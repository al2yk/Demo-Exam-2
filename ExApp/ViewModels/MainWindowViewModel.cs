using CommunityToolkit.Mvvm.ComponentModel;
using ExApp.Models;

namespace ExApp.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty] public ViewModelBase pageSwitcher = new AuthViewModel();
        public User? currentUser;
        public static MainWindowViewModel Instance;

        public MainWindowViewModel()
        {
            Instance = this;
        }
    }
}
