using ToDoApp.Models;

namespace ToDoApp.Services;
public class ToDoItemStore : IToDoItemStore
{
    private string DbPath = Path.Combine(FileSystem.AppDataDirectory, "ToDoItems.db");
    public ToDoItem AddToDoItem(string toDoItemTitle)
    {
        using var db = new LiteDB.LiteDatabase(DbPath);
        var toDoItem = new ToDoItem
        {
            Id = Guid.NewGuid(),
            Title = toDoItemTitle
        };
        db.GetCollection<ToDoItem>().Insert(toDoItem);
        OnToDoItemAdded?.Invoke(this, toDoItem);
        return toDoItem;
    }

    public List<ToDoItem> GetToDoItems()
    {
        using var db = new LiteDB.LiteDatabase(DbPath);
        return db.GetCollection<ToDoItem>().FindAll().ToList();
    }

    public void DeleteToDoItem(ToDoItem itemToDelete)
    {
        using var db = new LiteDB.LiteDatabase(DbPath);
        db.GetCollection<ToDoItem>().Delete(itemToDelete.Id);
    }

    public EventHandler<ToDoItem>? OnToDoItemAdded { get; set; }

    public EventHandler<ToDoItem>? OnToDoItemDeleted { get; set; }
}
