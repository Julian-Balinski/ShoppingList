using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingList.Models;

namespace ShoppingList.ViewModels
{
    public partial class ListItemViewModel : ObservableObject
    {
        public ListItemViewModel() { }
        public ListItemViewModel(string itemName, ListItemModel.MeasureTypeEnum measureType, bool optional)
        {
            ItemName = itemName;
            MeasureType = measureType;
            Optional = optional;
        }

        [ObservableProperty]
        bool crossOutStatus= false;

        [ObservableProperty]
        bool optional = false;

        [ObservableProperty]
        string itemName;

        [ObservableProperty]
        ListItemModel.MeasureTypeEnum measureType;

        [ObservableProperty]
        double count;

        [RelayCommand]
        void IncCount()
        {
            Count += 1;
        }

        [RelayCommand]
        void DecCount()
        {
            if (Count < 1)
                Count = 0;
            else
                Count -= 1;
        }

        [RelayCommand]
        void ToggleCrossOutItem()
        {
            CrossOutStatus = !CrossOutStatus;
        }
    }
}
