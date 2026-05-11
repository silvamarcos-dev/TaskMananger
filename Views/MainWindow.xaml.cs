using System.Windows;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Views;

public partial class MainWindow : Window
{
    private readonly AppDbContext _context;

    public MainWindow()
    {
        InitializeComponent();

        _context = new AppDbContextFactory().CreateDbContext();

        LoadTasks();
    }

    private void LoadTasks()
    {
        TasksGrid.ItemsSource = _context.Tasks.ToList();
    }

    private void NewTask_Click(object sender, RoutedEventArgs e)
    {
        var form = new TaskFormWindow();

        if (form.ShowDialog() == true)
        {
            _context.Tasks.Add(form.CreatedTask!);

            _context.SaveChanges();

            LoadTasks();
        }
    }
}