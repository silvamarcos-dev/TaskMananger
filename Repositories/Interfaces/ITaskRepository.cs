
using TaskManager.Models;

namespace TaskManager.Repositories.Interfaces;

public interface ITaskRepository
{
    Task<List<TaskItem>> GetAllAsync();
    Task AddAsync(TaskItem task);
    Task DeleteAsync(int id);
}
