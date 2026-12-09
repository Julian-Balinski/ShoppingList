using CommunityToolkit.Mvvm.ComponentModel;

namespace ShoppingList.Models
{
    public partial class ListItemModel : ObservableObject
    {
        public ListItemModel() { }
        public ListItemModel(string itemName, string categoryName, MeasureTypeEnum measureType, bool optional)
        {
            ItemName = itemName;
            CategoryName = categoryName;
            MeasureType = measureType;
            Optional = optional;
        }
        [ObservableProperty]
        bool crossOutStatus = false;
        public bool Optional { get; set; }
        public string ItemName { get; set; }
        public string CategoryName { get; set; }
        public MeasureTypeEnum MeasureType { get; set; }
        [ObservableProperty]
        decimal count;
    }
}
