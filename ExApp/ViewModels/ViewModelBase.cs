using CommunityToolkit.Mvvm.ComponentModel;
using ExApp.Models;

namespace ExApp.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    public SharonovaContext db = new SharonovaContext();
}
