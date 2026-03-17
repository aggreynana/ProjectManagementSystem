using Project_Management_System.Domain.Entities;

namespace Project_Management_System.Application.Interface;

public interface ITaskRepository
{
    Task AddTaskAsync(TaskItem task);
    Task<TaskItem?> GetTaskByIdAsync(Guid taskId);
    Task<TaskItem?> GetTaskByProjectIdAndTitleAsync(Guid projectId, string title);
    Task<IReadOnlyList<TaskItem>> GetTasksByProjectIdAsync( Guid projectId, Guid ownerUserId);
    Task DeleteTaskAsync(TaskItem task);
    Task SaveChangesAsync();
}