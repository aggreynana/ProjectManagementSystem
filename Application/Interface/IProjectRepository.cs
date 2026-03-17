using Project_Management_System.Domain.Entities;

namespace Project_Management_System.Application.Service;

public interface IProjectRepository
{
    Task AddProjectAsync(Project project);
    Task<Project?> GetProjectByIdAsync(Guid projectId, Guid ownerUserId);
    Task<IReadOnlyList<Project>> GetProjectsByOwnerIdAsync(Guid ownerUserId);
    Task DeleteProjectAsync(Project project);
    Task SaveChangesAsync();
}