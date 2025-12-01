using ToDoApp.Models;

namespace ToDoApp;

public interface IToDoItemStore
{
    ToDoItem AddToDoItem(string toDoItemTitle);
    List<ToDoItem> GetToDoItems();
    void DeleteToDoItem(ToDoItem itemToDelete);
    EventHandler<ToDoItem>? OnToDoItemAdded { get; set; }
    EventHandler<ToDoItem>? OnToDoItemDeleted { get; set; }
}
