
using TaskManager.Models;

namespace TaskManager.Services.Interfaces;

public interface ITaskService
{
    Task<List<TaskItem>> GetTasksAsync();
    Task CreateTaskAsync(TaskItem task);
}
