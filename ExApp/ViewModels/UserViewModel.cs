using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExApp.ViewModels
{
    public partial class UserViewModel : ViewModelBase
    {
        [ObservableProperty] User current;
        [ObservableProperty] bool isNotUser;
        [ObservableProperty] bool isAdmin;
        [ObservableProperty] List<Product> product;
        [ObservableProperty] List<Product> productCopy;


        [ObservableProperty] string search;
        [ObservableProperty] string errorFilter = "";

        [ObservableProperty] int selectedSaleFilter;

        public void Edit(Product product)
        {
            MainWindowViewModel.Instance.PageSwitcher = new EditViewModel(product);
        }
        public void Create()
        {
            MainWindowViewModel.Instance.PageSwitcher = new CreateViewModel();
        }
        public UserViewModel()
        {
            current = MainWindowViewModel.Instance.currentUser ?? new User { Surname = "Гость", Role = 3};
            isNotUser = current.Role == 1 || current.Role == 2;
            isAdmin = current.Role == 1;

            product = db.Products.Include(x => x.Category).Include(x => x.Manufacturer).Include(x => x.Type).Include(x => x.Provider).ToList();
            productCopy = product;
           
        }

        [RelayCommand]
        public void Exit()
        {
            MainWindowViewModel.Instance.PageSwitcher = new AuthViewModel();
            MainWindowViewModel.Instance.currentUser = null;
        }
        partial void OnSearchChanged(string value)
        {
            AllFilters();
        }

        partial void OnSelectedSaleFilterChanged(int value)
        {
            AllFilters();
        }
        private void AllFilters()
        {
            // 1. Создаю список фильтрованных продуктов
            List<Product> filtredlist = productCopy;
            ErrorFilter = " ";

            // 3. Искомый текст проверяю на не пустоту
            if (!string.IsNullOrWhiteSpace(search))
            {
                // 4. Искомый текст сплитую на части
                var split = search.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                // 5. Прогоняюсь по всем сплтинам 
                foreach (var item in split)
                {
                    // 6. Проверяю что сплит не пустой
                    if (!string.IsNullOrWhiteSpace(item))
                    {
                        // 7. Проверяю все нужные поля
                        filtredlist = filtredlist.Where(x =>
                        (x.Category.Name.Contains(item, StringComparison.OrdinalIgnoreCase) == true) ||
                        (x.Type.Name.Contains(item, StringComparison.OrdinalIgnoreCase) == true) ||
                        (x.Manufacturer.Name.Contains(item, StringComparison.OrdinalIgnoreCase) == true) ||
                        (x.Provider.Name.Contains(item, StringComparison.OrdinalIgnoreCase) == true) ||
                        (x.Description.Contains(item, StringComparison.OrdinalIgnoreCase) == true)).ToList();

                    }
                }
            }
            //тут фильтр
            switch (selectedSaleFilter)
            {
                default:
                    break;
                case 1:
                    filtredlist = filtredlist.Where(x => x.Sale >= 0 && x.Sale < 11).ToList();
                    break;
                case 2:
                    filtredlist = filtredlist.Where(x => x.Sale >= 11 && x.Sale < 15).ToList();
                    break;                   
                case 3:
                    filtredlist = filtredlist.Where(x => x.Sale >= 15).ToList();
                    break;
            }
            if (filtredlist.Count == 0)
            {
                ErrorFilter = "Нет таких продуктов";
            }
            Product = filtredlist;
        }
        [RelayCommand]
        public void OrderBy(int value)
        {
            switch (value)
            {
                default:
                    break;
                case 1:
                    {
                        AllFilters();
                        break;
                    }
                case 2:
                    {
                        Product = ProductCopy.OrderBy(x => x.Cost).ToList();
                        break;
                    }
                case 3:
                    {
                        Product = ProductCopy.OrderByDescending(x => x.Cost).ToList();
                        break;
                    }
            }
        }
    }
}
