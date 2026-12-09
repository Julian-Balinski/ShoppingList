using ShoppingList.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using System.Xml.Serialization;
using System.Text;
using CommunityToolkit.Maui.Storage;
using ShoppingList.Helpers;

namespace ShoppingList.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public MainViewModel()
        {
            CategoryList = new ObservableCollection<CategoryModel>([new("Fruits"), new("Vegtables"), new("Dairy"), new("Meats"), new("Baked Goods"), new("Drinks"), new("Misc.")]);
            foreach (var category in CategoryList)
                CatergoryNames.Add(category.Name);
        }

        public string[] MeasureTypes => ["Liters", "Kilograms", "Pieces"];
        [ObservableProperty]
        ObservableCollection<string> catergoryNames = new();

        [ObservableProperty]
        ObservableCollection<CategoryModel> categoryList;

        [ObservableProperty]
        string selectedCategory;

        [ObservableProperty]
        string entryCategoryName;

        [ObservableProperty]
        ListItemModel entryItem = new();

        [ObservableProperty]
        bool tabVisibilityStatus = false;

        [RelayCommand]
        void AddItem()
        {
            if (string.IsNullOrWhiteSpace(EntryItem.ItemName))
                return;
            CategoryModel tempCategory = CategoryList.FirstOrDefault(category => category.Name == SelectedCategory);
            if (tempCategory != null)
            {
                tempCategory.Items.Add(new ListItemModel(EntryItem.ItemName, SelectedCategory, EntryItem.MeasureType, EntryItem.CrossOutStatus));
                tempCategory.SortItems();
                EntryItem = new();
            }
            else
            {
                Shell.Current.DisplayAlert("No Category","You have no item categories.\nAdd a category to be able to add items to the shopping list.","OK");
            }
        }

        [RelayCommand]
        void ToggleCategoryVisibility(CategoryModel category)
        {
            category.VisibilityStatus = !category.VisibilityStatus;
        }

        [RelayCommand]
        void IncCount(ListItemModel item)
        {
            item.Count += 1;
        }

        [RelayCommand]
        void DecCount(ListItemModel item)
        {
            if (item.Count < 1)
                item.Count = 0;
            else
                item.Count -= 1;
        }

        [RelayCommand]
        void ToggleCrossOutItem(ListItemModel item)
        {
            item.CrossOutStatus = !item.CrossOutStatus;
        }

        [RelayCommand]
        void AddCategory()
        {
            if (string.IsNullOrWhiteSpace(EntryCategoryName))
                return;
            CategoryList.Add(new CategoryModel(EntryCategoryName));
            CatergoryNames.Add(EntryCategoryName);
            SelectedCategory = EntryCategoryName;
            EntryCategoryName = string.Empty;
        }

        [RelayCommand]
        void DeleteCategory(CategoryModel category)
        {
            if (CatergoryNames.Contains(category.Name))
            {
                CatergoryNames.Remove(category.Name);
            }
            if (CategoryList.Contains(category))
            {
                CategoryList.Remove(category);
            }
        }

        [RelayCommand]
        void DeleteItem(ListItemModel item)
        {
            var temp = CategoryList.FirstOrDefault(category => category.Name == item.CategoryName);
            if (temp.Items.Contains(item))
            {
                temp.Items.Remove(item);
                temp.SortItems();
            }
        }

        [RelayCommand]
        public void SortItems(ListItemModel item)
        {
            CategoryList.FirstOrDefault(category => category.Name == item.CategoryName).SortItems();
        }

        [RelayCommand]
        void ToggleAdditionTab()
        {
            TabVisibilityStatus = !TabVisibilityStatus;
        }

        [RelayCommand]
        private async Task ImportShoppingList()
        {
            PickOptions pickOptions = new()
            {
                PickerTitle = "Select a xml file",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, [".xml"] },
                    { DevicePlatform.Android, ["application/xml","text/xml"] },
                    { DevicePlatform.iOS, ["public.xml"] },
                    { DevicePlatform.macOS, ["public.xml"] },
                })
            };

            FileResult? fileResult = await FilePicker.Default.PickAsync(pickOptions);
            if (fileResult == null) return;
            CategoryList.Clear();
            using (FileStream fs = new FileStream(fileResult.FullPath, FileMode.OpenOrCreate))
            {
                XmlSerializer serializer = new XmlSerializer(CategoryList.GetType());
                CategoryList = serializer.Deserialize(fs) as ObservableCollection<CategoryModel>;
            }
            foreach (var category in CategoryList)
                CatergoryNames.Add(category.Name);
            SelectedCategory = CatergoryNames[0];
        }

        [RelayCommand]
        private async Task ExportShoppingList()
        {
            using (var sw = new UTF8StringWriter())
            {
                var serializer = new XmlSerializer(CategoryList.GetType());
                serializer.Serialize(sw, CategoryList);
                MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(sw.ToString()));
                await FileSaver.Default.SaveAsync("Shoping List.xml", ms);
            }
        }
    }
}
