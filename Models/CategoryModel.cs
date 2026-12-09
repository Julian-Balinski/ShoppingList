using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingList.Models
{
    public partial class CategoryModel : ObservableObject
    {
        public CategoryModel() { }
        public CategoryModel(string name)
        {
            Name = name;
        }
        [ObservableProperty]
        bool visibilityStatus;
        public string Name { get; set; }
        [ObservableProperty]
        ObservableCollection<ListItemModel> items = [];

        public void SortItems()
        {
            IEnumerable<ListItemModel> tempEnumerable = Items.OrderBy(item => item.ItemName);
            tempEnumerable = tempEnumerable.OrderBy(item => item.CrossOutStatus);
            Items = new(tempEnumerable);
        }
    }
}
