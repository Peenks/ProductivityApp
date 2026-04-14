using System.Text.Json.Serialization;

namespace ToDoList.Models;

public class GetItemsResponse
{
    public int status { get; set; }

    [JsonPropertyName("data")]
    public Dictionary<string, TodoItem>? data { get; set; }

    public string? count { get; set; }
}