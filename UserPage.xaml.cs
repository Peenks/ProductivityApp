namespace ToDoList.Pages;

public partial class UserPage : ContentPage
{
    public UserPage()
    {
        InitializeComponent();
    }

    private async void GoBack(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    [Obsolete]
    private async void SignOut(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Sign Out", "Are you sure you want to sign out?", "Yes", "No");

        if (confirm)
        {
            Application.Current!.MainPage = new NavigationPage(new LoginPage());
        }
    }
}