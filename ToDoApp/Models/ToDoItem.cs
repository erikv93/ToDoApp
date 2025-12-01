using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoApp.Models;

public class ToDoItem
{
    public required Guid Id { get; set; }
    public required string Title { get; set; }
    public bool IsCompleted { get; set; }
}
