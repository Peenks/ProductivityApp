using System.Text;
using System.Text.Json;
using ToDoList.Models;

namespace ToDoList.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    
    public async Task<ApiResponse> SignUpAsync(SignUpRequest request)
    {
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("signup_action.php", content);
        var responseBody = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<ApiResponse>(responseBody, _jsonOptions);

        return result ?? new ApiResponse
        {
            status = (int)response.StatusCode,
            message = "Invalid server response."
        };
    }

    
    public async Task<SignInResponse> SignInAsync(string email, string password)
    {
        var url = $"signin_action.php?email={Uri.EscapeDataString(email)}&password={Uri.EscapeDataString(password)}";

        var response = await _httpClient.GetAsync(url);
        var responseBody = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<SignInResponse>(responseBody, _jsonOptions);

        return result ?? new SignInResponse
        {
            status = (int)response.StatusCode,
            message = "Invalid server response."
        };
    }

    
    public async Task<List<TodoItem>> GetItemsAsync(int userId, string status)
    {
        var url = $"getItems_action.php?status={status}&user_id={userId}";

        var response = await _httpClient.GetAsync(url);
        var responseBody = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<GetItemsResponse>(responseBody, _jsonOptions);

        if (result?.status == 200 && result.data != null)
        {
            return result.data.Values.ToList();
        }

        return new List<TodoItem>();
    }

    
    public async Task<AddItemResponse?> AddItemAsync(string name, string description, int userId)
    {
        var body = new
        {
            item_name = name,
            item_description = description,
            user_id = userId
        };

        var json = JsonSerializer.Serialize(body);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("addItem_action.php", content);
        var responseBody = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<AddItemResponse>(responseBody, _jsonOptions);
    }

    
    public async Task<ApiResponse?> UpdateItemAsync(int itemId, string name, string description)
    {
        var body = new
        {
            item_name = name,
            item_description = description,
            item_id = itemId
        };

        var request = new HttpRequestMessage(HttpMethod.Put, "editItem_action.php")
        {
            Content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json"
            )
        };

        var response = await _httpClient.SendAsync(request);
        var responseBody = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<ApiResponse>(responseBody, _jsonOptions);
    }

    
    public async Task<ApiResponse?> ChangeStatusAsync(int itemId, string status)
    {
        var body = new
        {
            status = status, 
            item_id = itemId
        };

        var request = new HttpRequestMessage(HttpMethod.Put, "statusItem_action.php")
        {
            Content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json"
            )
        };

        var response = await _httpClient.SendAsync(request);
        var responseBody = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<ApiResponse>(responseBody, _jsonOptions);
    }

    
    public async Task<ApiResponse?> DeleteItemAsync(int itemId)
    {
        var response = await _httpClient.DeleteAsync($"deleteItem_action.php?item_id={itemId}");
        var responseBody = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<ApiResponse>(responseBody, _jsonOptions);
    }
}