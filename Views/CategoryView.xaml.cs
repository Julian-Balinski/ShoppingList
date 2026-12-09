using ShoppingList.ViewModels;

namespace ShoppingList.Views;

public partial class CategoryView : ContentView
{
	public CategoryView()
	{
		InitializeComponent();
	}

	public CategoryView(CategoryViewModel vm)
	{
        InitializeComponent();
		BindingContext = vm;
    }
}