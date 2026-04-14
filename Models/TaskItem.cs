using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ToDoList.Models;

public class TaskItem : INotifyPropertyChanged
{
    string title;
    string description;
    string icon;
    string taskColor;
    bool isCompleted;
    string buttonIcon;
    string buttonText;

    public string Title
    {
        get => title;
        set { title = value; OnPropertyChanged(); }
    }

    public string Description
    {
        get => description;
        set { description = value; OnPropertyChanged(); }
    }

    public string Icon
    {
        get => icon;
        set { icon = value; OnPropertyChanged(); }
    }

    public string TaskColor
    {
        get => taskColor;
        set { taskColor = value; OnPropertyChanged(); }
    }

    public bool IsCompleted
    {
        get => isCompleted;
        set { isCompleted = value; OnPropertyChanged(); }
    }

    public string ButtonIcon
    {
        get => buttonIcon;
        set { buttonIcon = value; OnPropertyChanged(); }
    }

    public string ButtonText
    {
        get => buttonText;
        set { buttonText = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    void OnPropertyChanged([CallerMemberName] string name = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}