using ShoppingList.ViewModels;

namespace ShoppingList
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        private void SelectDefaultValues(object sender, EventArgs e)
        {
            CategoryPicker.SelectedIndex = 0;
            MeasureTypePicker.SelectedIndex = 0;
        }
    }
}
