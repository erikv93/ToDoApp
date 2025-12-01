using ToDoApp.Pages.AddToDoItem;

namespace ToDoApp.Models;

public partial class AddToDoItemPage : ContentPage
{
	public AddToDoItemPage(AddToDoItemPageViewModel addToDoItemPageViewModel)
	{
		InitializeComponent();
		BindingContext = addToDoItemPageViewModel;
    }
}