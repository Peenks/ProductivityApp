using ToDoList.Services;

namespace ToDoList.Pages;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _apiService;

    public LoginPage()
    {
        InitializeComponent();

        _apiService = Application.Current?.Handler?.MauiContext?.Services?.GetService<ApiService>()
                      ?? new ApiService(new HttpClient
                      {
                          BaseAddress = new Uri("https://todo-list.dcism.org/"),
                          Timeout = TimeSpan.FromSeconds(30)
                      });
    }

    private async void LoginClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(emailEntry.Text) ||
            string.IsNullOrWhiteSpace(passwordEntry.Text))
        {
            await DisplayAlert("Error", "Please enter email and password.", "OK");
            return;
        }

        try
        {
            loginButton.IsEnabled = false;
            loginButton.Text = "Logging in...";

            var result = await _apiService.SignInAsync(
                emailEntry.Text.Trim(),
                passwordEntry.Text.Trim()
            );

            await DisplayAlert("Debug", $"status={result.status}, message={result.message}", "OK");

            if (result.status == 200 && result.data != null)
            {
                Application.Current!.MainPage = new NavigationPage(new MainPage());
            }
            else
            {
                await DisplayAlert("Error", result.message, "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.ToString(), "OK");
        }
        finally
        {
            loginButton.IsEnabled = true;
            loginButton.Text = "Login";
        }
    }

    private async void GoToSignUp(object sender, TappedEventArgs e)
    {
        await Navigation.PushAsync(new SignUpPage());
    }
}