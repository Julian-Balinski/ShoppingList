using ShoppingList.ViewModels;

namespace ShoppingList.Views;

public partial class ListItemView : ContentView
{
	public ListItemView() {
		InitializeComponent();
	}

	public ListItemView(ListItemViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}