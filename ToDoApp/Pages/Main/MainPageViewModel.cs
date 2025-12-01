using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using ToDoApp.Models;
using ToDoApp.Services;

namespace ToDoApp;

public class MainPageViewModel(IToDoItemStore toDoItemStore) : BindableObject
{
    public ObservableCollection<ToDoItem> ToDoListItems { get; set; } = new ObservableCollection<ToDoItem>(toDoItemStore.GetToDoItems());
    private ToDoItem? _selectedToDoItem;
    public ToDoItem? SelectedToDoItem
    {
        get
        {
            return _selectedToDoItem;
        }
        set
        {
            _selectedToDoItem = value;
            this.OnPropertyChanged(nameof(IsDeleteButtonVisible));
            this.OnPropertyChanged(nameof(SelectedToDoItem));
        }
    }
    public bool IsDeleteButtonVisible => SelectedToDoItem != null;
    public ICommand DeleteToDoItemCommand => new Command(() =>
    {
        if (SelectedToDoItem == null)
        {
           return;
        }

        toDoItemStore.DeleteToDoItem(SelectedToDoItem);
        ToDoListItems.Remove(SelectedToDoItem);
        SelectedToDoItem = null;
    });

    public ICommand CancelSelectionCommand => new Command(() =>
    {
        SelectedToDoItem = null;
    });
}
