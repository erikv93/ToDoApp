using System.Windows.Input;
using ToDoApp.Models;
using ToDoApp.Services;
namespace ToDoApp.Pages.AddToDoItem;

public class AddToDoItemPageViewModel
{
    private readonly IToDoItemStore _toDoItemStore;
    public AddToDoItemPageViewModel(IToDoItemStore toDoItemStore)
    {
        AddToDoItemClickedCommand = new Command(() => AddItem());
        _toDoItemStore = toDoItemStore;
    }

    public required string ToDoItemTitle { get; set; } = "";
    public ICommand AddToDoItemClickedCommand { get; private set; }

    private void AddItem()
    {
        _toDoItemStore.AddToDoItem(ToDoItemTitle);
    }
}