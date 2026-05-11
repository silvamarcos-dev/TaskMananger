using System.Windows;
using TaskManager.Models;
using TaskManager.Models.Enums;

namespace TaskManager.Views;

public partial class TaskFormWindow : Window
{
    public TaskItem? CreatedTask { get; private set; }

    public TaskFormWindow()
    {
        InitializeComponent();

        DueDatePicker.SelectedDate = DateTime.Now.AddDays(1);
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleBox.Text))
        {
            MessageBox.Show("Digite um título.");
            return;
        }

        CreatedTask = new TaskItem
        {
            Title = TitleBox.Text,
            Description = DescriptionBox.Text,
            Category = CategoryBox.Text,
            DueDate = DueDatePicker.SelectedDate ?? DateTime.Now,
            CreatedAt = DateTime.Now,
            Priority = PriorityLevel.Medium,
            Status = TaskItemStatus.Pending
        };

        DialogResult = true;

        Close();
    }
}