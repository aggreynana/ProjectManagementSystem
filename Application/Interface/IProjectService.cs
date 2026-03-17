using Project_Management_System.Application.DTOs.Responses;
using Project_Management_System.Domain.Entities;

namespace Project_Management_System.Application.Interface;

public interface IProjectService
{
    Task<ProjectDto> CreateProjectAsync(Guid userId, string projectName);
    Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(Guid ownerUserId);
    Task<ProjectDto?> GetProjectByIdAsync(Guid ProjectId, Guid ownerUserId);
    Task<bool> DeleteProjectAsync(Guid ProjectId, Guid ownerUserId);
}