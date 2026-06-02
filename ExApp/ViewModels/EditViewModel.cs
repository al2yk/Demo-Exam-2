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
    public partial class EditViewModel : ViewModelBase
    {
        [ObservableProperty] Product? productt;
        [ObservableProperty] List<Models.Type> types;
        [ObservableProperty] List<Provider> providers;
        [ObservableProperty] List<Manufacture> manufacturers;
        [ObservableProperty] List<Category> category;
        [ObservableProperty] bool canDelete;
        [ObservableProperty] string error = " ";

        public EditViewModel(Product product)
        {
            productt = db.Products.FirstOrDefault(x => x.Id == product.Id);
            types = db.Types.ToList();
            providers = db.Providers.ToList();
            manufacturers = db.Manufactures.ToList();
            category = db.Categories.ToList();
            canDelete = db.Orderdetails.Any(x => x.ArticleId == product.Id);
        }

        [RelayCommand]
        public void GoBack()
        {
            MainWindowViewModel.Instance.PageSwitcher = new UserViewModel();
        }
        public void Save()
        {
            db.SaveChanges();
            GoBack();
        }
        [RelayCommand]
        public void Delete()
        {
            if (CanDelete)
            {
                Error = "Невозможно удалить, товар находится в заказе";
                return;
            }
            else
            {
                db.Products.Remove(Productt);
                db.SaveChanges();
                MainWindowViewModel.Instance.PageSwitcher = new UserViewModel();
            }
        }
    }
}
