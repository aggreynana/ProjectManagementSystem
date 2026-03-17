using Project_Management_System.Application.DTOs.Responses;
using Project_Management_System.Application.Interface;
using Project_Management_System.Domain.Entities;

namespace Project_Management_System.Application.Service;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }


    public async Task<ProjectDto> CreateProjectAsync(Guid userId, string projectName)
    {
        var project = new Project
        {
            Id = Guid.NewGuid(),
            OwnerUserId = userId,
            Name = projectName
        };

        if (project.Name == projectName)
            throw new ArgumentException("this project name already exist!!");


        await _projectRepository.AddProjectAsync(project);
        await _projectRepository.SaveChangesAsync();

        return new ProjectDto
        {
            Id = project.Id,
            Name = project.Name
        };
    }


    public async Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(Guid ownerUserId)
    {
        var project = await _projectRepository.GetProjectsByOwnerIdAsync(ownerUserId);

        return project.Select(p => new ProjectDto
        {
            Id = p.Id,
            Name = p.Name
        }).ToList();
    }


    public async Task<ProjectDto?> GetProjectByIdAsync(Guid ProjectId, Guid ownerUserId)
    {
        var project = await _projectRepository.GetProjectByIdAsync(ProjectId, ownerUserId) ?? throw new ArgumentException("this project opearation failed!!");

        return new ProjectDto
        {
            Id = project.Id,
            Name = project.Name
        };
    }

    public async Task<bool> DeleteProjectAsync(Guid ProjectId, Guid ownerUserId)
    {
        var project = await _projectRepository.GetProjectByIdAsync(ProjectId, ownerUserId);

        if (project is null) return false;

        await _projectRepository.DeleteProjectAsync(project);
        await _projectRepository.SaveChangesAsync();
        return true;
    }
}