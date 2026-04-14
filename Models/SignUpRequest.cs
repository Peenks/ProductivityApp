namespace ToDoList.Models;

public class SignUpRequest
{
    public string first_name { get; set; } = string.Empty;
    public string last_name { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public string password { get; set; } = string.Empty;
    public string confirm_password { get; set; } = string.Empty;
}