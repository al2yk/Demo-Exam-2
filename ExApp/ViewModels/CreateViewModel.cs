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
    public partial class CreateViewModel : ViewModelBase
    {
        [ObservableProperty] Product product = new Product();
        [ObservableProperty] List<Models.Type> types;
        [ObservableProperty] List<Provider> providers;
        [ObservableProperty] List<Manufacture> manufacturers;
        [ObservableProperty] List<Category> category;

        [ObservableProperty] Category selectedCategory;
        [ObservableProperty] Manufacture selectedManufacturer;
        [ObservableProperty] Provider selectedProvider;
        [ObservableProperty] Models.Type selectedType;


        [ObservableProperty] string errorMessage = " ";

        public CreateViewModel()
        {
            types = db.Types.ToList();
            providers = db.Providers.ToList();
            manufacturers = db.Manufactures.ToList();
            category = db.Categories.ToList();
        }

        [RelayCommand]
        public void GoBack()
        {
            MainWindowViewModel.Instance.PageSwitcher = new UserViewModel();
        }
        [RelayCommand]
        public void Create()
        {
            if (selectedCategory!=null && selectedManufacturer != null && selectedProvider != null && selectedType != null)
            {
                Product.CategoryId = SelectedCategory.Id;
                Product.ManufacturerId = selectedManufacturer.Id;
                Product.ProviderId = selectedProvider.Id;
                Product.TypeId = selectedType.Id;
                Product.Photo = " ";
            }

            if (Product.ManufacturerId.HasValue && Product.CategoryId.HasValue && Product.TypeId.HasValue && Product.ProviderId.HasValue
                && Product.Cost.HasValue && Product.Sale.HasValue && !string.IsNullOrWhiteSpace(Product.Description) && !string.IsNullOrWhiteSpace(Product.Article)
                && !string.IsNullOrWhiteSpace(Product.Unit))
            {
                Product.Id = db.Products.Max(x => x.Id) + 1;
                db.Products.Add(Product);
                db.SaveChanges();
                MainWindowViewModel.Instance.PageSwitcher = new UserViewModel();
            }
            else {
                ErrorMessage = "Есть незаполненные или некорректные данные";
                return;
            }
        }
    }
}
