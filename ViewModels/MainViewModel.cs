using ShoppingList.Models;

namespace ShoppingList.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public MainViewModel()
        {
            CategoryList = new ObservableCollection<CategoryViewModel>([new("Fruits"), new("Vegtables"), new("Dairy"), new("Meats"), new("Baked Goods"), new("Drinks"), new("Misc.")]);
        }

        [ObservableProperty]
        ObservableCollection<CategoryViewModel> categoryList;

        [ObservableProperty]
        string entryItemName;

        [ObservableProperty]
        string entryCategoryName;

        [ObservableProperty]
        int entryMeasureType;

        [ObservableProperty]
        CategoryViewModel entryCategory;

        [ObservableProperty]
        bool entryOptional = false;

        [ObservableProperty]
        bool tabVisibilityStatus = false;

        [RelayCommand]
        void AddItem()
        {
            if (string.IsNullOrWhiteSpace(EntryItemName))
                return;
            CategoryViewModel tempCategory = CategoryList.Where(category => category.CategoryName == EntryCategory.CategoryName).ElementAt(0);
            tempCategory.CategoryItems.Add(new ListItemViewModel(EntryItemName, (ListItemModel.MeasureTypeEnum)EntryMeasureType, EntryOptional));
            tempCategory.SortItems();
            EntryItemName = string.Empty;
            EntryMeasureType = 0;
            EntryCategory = CategoryList[0];
            EntryOptional = false;
        }


        [RelayCommand]
        void AddCategory()
        {
            if (string.IsNullOrWhiteSpace(EntryCategoryName))
                return;
            CategoryList.Add(new CategoryViewModel(EntryCategoryName));
            EntryCategoryName = string.Empty;
        }

        [RelayCommand]
        void DeleteCategory(CategoryViewModel category)
        {
            if (CategoryList.Contains(category))
            {
                CategoryList.Remove(category);
            }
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
                CategoryList = serializer.Deserialize(fs) as ObservableCollection<CategoryViewModel>;
            }
            EntryCategory = CategoryList[0];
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
