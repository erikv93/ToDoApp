using ToDoApp.Models;
using ToDoApp.Services;

namespace ToDoApp;

public partial class MainPage : ContentPage
{
    private readonly AddToDoItemPage _addToDoItemPage;
    private readonly MainPageViewModel _mainPageViewModel;

    public MainPage(MainPageViewModel mainPageViewModel, AddToDoItemPage addToDoItemPage, IToDoItemStore toDoItemStore)
    {
        InitializeComponent();
        BindingContext = mainPageViewModel;
        _addToDoItemPage = addToDoItemPage;
        _mainPageViewModel = mainPageViewModel;
        toDoItemStore.OnToDoItemAdded += (s, e) =>
        {
            _mainPageViewModel.ToDoListItems.Add(e);
            Navigation.PopToRootAsync();
        };
    }
    
    private void GoToAddToDoItemPageClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(_addToDoItemPage);
    }
}
