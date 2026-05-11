
using TaskManager.Models;
using TaskManager.Repositories.Interfaces;
using TaskManager.Services.Interfaces;

namespace TaskManager.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<TaskItem>> GetTasksAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task CreateTaskAsync(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Title))
            throw new Exception("Title is required.");

        await _repository.AddAsync(task);
    }
}
