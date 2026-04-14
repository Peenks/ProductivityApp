namespace ToDoList.Models;

public class AddItemResponse
{
    public int status { get; set; }
    public TodoItem? data { get; set; }
    public string message { get; set; } = "";
}