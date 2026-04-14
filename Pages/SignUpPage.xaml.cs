using ToDoList.Models;
using ToDoList.Services;

namespace ToDoList.Pages;

public partial class SignUpPage : ContentPage
{
    private readonly ApiService _apiService;

    public SignUpPage()
    {
        InitializeComponent();
        _apiService = Application.Current?.Handler?.MauiContext?.Services?.GetService<ApiService>()
                      ?? new ApiService(new HttpClient
                      {
                          BaseAddress = new Uri("https://todo-list.dcism.org/")
                      });
    }

    private async void SignUpClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(firstNameEntry.Text) ||
            string.IsNullOrWhiteSpace(lastNameEntry.Text) ||
            string.IsNullOrWhiteSpace(emailEntry.Text) ||
            string.IsNullOrWhiteSpace(passwordEntry.Text) ||
            string.IsNullOrWhiteSpace(confirmPasswordEntry.Text))
        {
            await DisplayAlert("Error", "Please fill in all fields.", "OK");
            return;
        }

        if (passwordEntry.Text != confirmPasswordEntry.Text)
        {
            await DisplayAlert("Error", "Passwords do not match.", "OK");
            return;
        }

        try
        {
            signUpButton.IsEnabled = false;
            signUpButton.Text = "Signing Up...";

            var request = new SignUpRequest
            {
                first_name = firstNameEntry.Text.Trim(),
                last_name = lastNameEntry.Text.Trim(),
                email = emailEntry.Text.Trim(),
                password = passwordEntry.Text,
                confirm_password = confirmPasswordEntry.Text
            };

            var result = await _apiService.SignUpAsync(request);

            if (result.status == 200)
            {
                await DisplayAlert("Success", result.message, "OK");
                await Navigation.PopAsync();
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
            signUpButton.IsEnabled = true;
            signUpButton.Text = "Sign Up";
        }
    }

    private async void GoToLogin(object sender, TappedEventArgs e)
    {
        await Navigation.PopAsync();
    }
}