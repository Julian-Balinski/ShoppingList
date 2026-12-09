using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingList.Models;
using System.Collections.ObjectModel;

namespace ShoppingList.ViewModels
{
    public partial class CategoryViewModel : ObservableObject
    {
        public CategoryViewModel()
        {
            CategoryItems = new ObservableCollection<ListItemViewModel>();
        }
        public CategoryViewModel(string categoryName)
        {
            CategoryName = categoryName;
            CategoryItems = new ObservableCollection<ListItemViewModel>();
        }

        [ObservableProperty]
        ObservableCollection<ListItemViewModel> categoryItems;

        [ObservableProperty]
        string categoryName;

        [ObservableProperty]
        bool categoryVisibilityStatus = false;

        [RelayCommand]
        void DeleteItem(ListItemViewModel item)
        {
            if (CategoryItems.Contains(item))
            {
                CategoryItems.Remove(item);
                SortItems();
            }
        }

        [RelayCommand]
        public void SortItems()
        {
            IEnumerable<ListItemViewModel> tempEnumerable = CategoryItems.OrderBy(item => item.ItemName);
            tempEnumerable = tempEnumerable.OrderBy(item => item.CrossOutStatus);
            ObservableCollection<ListItemViewModel> tempItems = new(tempEnumerable);
            CategoryItems = tempItems;
        }

        [RelayCommand]
        void ToggleCategoryVisibility()
        {
            CategoryVisibilityStatus = !CategoryVisibilityStatus;
        }
    }
}
