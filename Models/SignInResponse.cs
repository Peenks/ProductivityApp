namespace ToDoList.Models;

public class SignInResponse
{
    public int status { get; set; }
    public UserData? data { get; set; }
    public string message { get; set; } = string.Empty;
}