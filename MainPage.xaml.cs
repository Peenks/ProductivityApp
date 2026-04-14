using System.Collections.ObjectModel;
using ToDoList.Models;
using ToDoList.Pages;

namespace ToDoList;

public partial class MainPage : ContentPage
{
    public ObservableCollection<TaskItem> OngoingTasks { get; set; } = new();
    public ObservableCollection<TaskItem> CompletedTasks { get; set; } = new();

    bool viewingCompleted = false;

    public MainPage()
    {
        InitializeComponent();

        dateLabel.Text = DateTime.Now.ToString("MMMM dd, yyyy");

        OngoingTasks.Add(new TaskItem
        {
            Title = "Go to Grocery",
            Description = "Milk, Eggs, Flour, Sugar",
            Icon = "icon1.png",
            ButtonText = "○",
            TaskColor = "#FFC8DD"
        });

        OngoingTasks.Add(new TaskItem
        {
            Title = "Email client",
            Description = "Financial Assistance",
            Icon = "icon2.png",
            ButtonText = "○",
            TaskColor = "#BDE0FE"
        });

        OngoingTasks.Add(new TaskItem
        {
            Title = "Find a Thesis Partner",
            Description = "Find reliable partner",
            Icon = "icon3.png",
            ButtonText = "○",
            TaskColor = "#FFE8C9"
        });

        OngoingTasks.Add(new TaskItem
        {
            Title = "Work-out",
            Description = "Work on your endurance",
            Icon = "icon4.png",
            ButtonText = "○",
            TaskColor = "#E7C6FF"
        });

        OngoingTasks.Add(new TaskItem
        {
            Title = "Cook Dinner",
            Description = "Steak, Sausage and Mashed Potato",
            Icon = "icon5.png",
            ButtonText = "○",
            TaskColor = "#D3F8E2"
        });

        taskList.ItemsSource = OngoingTasks;
    }

    private async void AddTask(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TaskFormPage(OngoingTasks));
    }

    private void TaskButtonClicked(object sender, EventArgs e)
    {
        Button? btn = sender as Button;
        if (btn == null) return;

        TaskItem? task = btn.BindingContext as TaskItem;
        if (task == null) return;

        if (!viewingCompleted)
        {
            task.ButtonText = "";
            task.ButtonIcon = "back_icon.png";

            OngoingTasks.Remove(task);
            CompletedTasks.Add(task);
        }
        else
        {
            task.ButtonText = "○";
            task.ButtonIcon = "";

            CompletedTasks.Remove(task);
            OngoingTasks.Add(task);
        }
    }

    private void ShowOngoing(object sender, EventArgs e)
    {
        viewingCompleted = false;
        taskList.ItemsSource = OngoingTasks;

        ongoingTab.TextDecorations = TextDecorations.Underline;
        completedTab.TextDecorations = TextDecorations.None;
    }

    private void ShowCompleted(object sender, EventArgs e)
    {
        viewingCompleted = true;
        taskList.ItemsSource = CompletedTasks;

        completedTab.TextDecorations = TextDecorations.Underline;
        ongoingTab.TextDecorations = TextDecorations.None;
    }

    private async void OpenTask(object sender, SelectionChangedEventArgs e)
    {
        var task = e.CurrentSelection.FirstOrDefault() as TaskItem;

        if (task != null)
        {
            if (viewingCompleted)
                await Navigation.PushAsync(new TaskFormPage(CompletedTasks, task));
            else
                await Navigation.PushAsync(new TaskFormPage(OngoingTasks, task));
        }

        taskList.SelectedItem = null;
    }

    private async void OpenUserPage(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new UserPage());
    }

    [Obsolete]
    private async void SignOutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Sign Out", "Are you sure you want to sign out?", "Yes", "No");

        if (confirm)
        {
            Application.Current!.MainPage = new NavigationPage(new LoginPage());
        }
    }
}