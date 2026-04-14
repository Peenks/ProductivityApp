using System.Collections.ObjectModel;
using ToDoList.Models;

namespace ToDoList.Pages;

public partial class TaskFormPage : ContentPage
{
    ObservableCollection<TaskItem> tasks;
    TaskItem currentTask;

    string selectedIcon = "icon1.png";
    string selectedColor = "#FFC8DD";

    public TaskFormPage(ObservableCollection<TaskItem> taskList, TaskItem task = null)
    {
        InitializeComponent();

        tasks = taskList;
        currentTask = task;

        if (task != null)
        {
            titleEntry.Text = task.Title;
            descriptionEntry.Text = task.Description;

            selectedIcon = task.Icon;
            selectedColor = task.TaskColor;

            selectedIconImage.Source = selectedIcon;
            taskFrame.BackgroundColor = Color.FromArgb(selectedColor);
            titleEntry.BackgroundColor = Color.FromArgb(selectedColor);
        }
    }

    private async void SaveTask(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(titleEntry.Text))
        {
            await DisplayAlert("Error", "Please enter a task title.", "OK");
            return;
        }

        if (currentTask == null)
        {
            tasks.Add(new TaskItem
            {
                Title = titleEntry.Text,
                Description = descriptionEntry.Text,
                Icon = selectedIcon,
                TaskColor = selectedColor,
                ButtonText = "○",
                ButtonIcon = ""
            });
        }
        else
        {
            currentTask.Title = titleEntry.Text;
            currentTask.Description = descriptionEntry.Text;
            currentTask.Icon = selectedIcon;
            currentTask.TaskColor = selectedColor;
        }

        await Navigation.PopAsync();
    }

    private async void DeleteTask(object sender, EventArgs e)
    {
        if (currentTask != null)
            tasks.Remove(currentTask);

        await Navigation.PopAsync();
    }

    private async void Back(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void CloseDropdowns(object sender, EventArgs e)
    {
        iconPicker.IsVisible = false;
        colorPicker.IsVisible = false;
        overlay.IsVisible = false;
    }

    private void OnToggleIconPicker(object sender, EventArgs e)
    {
        bool show = !iconPicker.IsVisible;

        iconPicker.IsVisible = show;
        colorPicker.IsVisible = false;
        overlay.IsVisible = show;
    }

    private void OnToggleColorPicker(object sender, EventArgs e)
    {
        bool show = !colorPicker.IsVisible;

        colorPicker.IsVisible = show;
        iconPicker.IsVisible = false;
        overlay.IsVisible = show;
    }

    private void PickIcon(string icon)
    {
        selectedIcon = icon;
        selectedIconImage.Source = selectedIcon;

        CloseDropdowns(null, null);
    }

    private void PickIcon1(object sender, EventArgs e) => PickIcon("icon1.png");
    private void PickIcon2(object sender, EventArgs e) => PickIcon("icon2.png");
    private void PickIcon3(object sender, EventArgs e) => PickIcon("icon3.png");
    private void PickIcon4(object sender, EventArgs e) => PickIcon("icon4.png");
    private void PickIcon5(object sender, EventArgs e) => PickIcon("icon5.png");

    private async void PickColor(string color)
    {
        selectedColor = color;

        await taskFrame.FadeTo(0.3, 100);

        taskFrame.BackgroundColor = Color.FromArgb(color);
        titleEntry.BackgroundColor = Color.FromArgb(color);

        await taskFrame.FadeTo(1, 100);

        CloseDropdowns(null, null);
    }

    private void PickPink(object sender, EventArgs e) => PickColor("#FFC8DD");
    private void PickBlue(object sender, EventArgs e) => PickColor("#BDE0FE");
    private void PickYellow(object sender, EventArgs e) => PickColor("#FFE8C9");
    private void PickPurple(object sender, EventArgs e) => PickColor("#E7C6FF");
    private void PickGreen(object sender, EventArgs e) => PickColor("#D3F8E2");
}