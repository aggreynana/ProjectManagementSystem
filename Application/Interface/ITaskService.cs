using Project_Management_System.Application.DTOs.Responses;
using Project_Management_System.Domain.Entities;

namespace Project_Management_System.Application.Interface;

public interface ITaskService
{
    Task<TaskDto> CreateTaskAsync(string title, Guid projectId, Guid ownerUserId );
    Task<IReadOnlyList<TaskDto>> GetTasksByProjectAsync(Guid projectId ,Guid ownerUserId );
    Task<TaskDto?> GetTaskByIdAsync(Guid taskId, Guid projectId, Guid ownerUserId );
    Task<bool> DeleteTaskAsync(Guid taskId, Guid projectId, Guid ownerUserId);
    
}