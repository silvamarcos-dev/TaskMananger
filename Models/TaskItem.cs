
using TaskManager.Models.Enums;

namespace TaskManager.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public PriorityLevel Priority { get; set; }
    public TaskItemStatus Status { get; set; }
    public string Category { get; set; } = string.Empty;
}
