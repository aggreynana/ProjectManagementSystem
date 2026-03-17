using Microsoft.EntityFrameworkCore;
using Project_Management_System.Application.DTOs.Responses;
using Project_Management_System.Application.Interface;
using Project_Management_System.Domain.Entities;
using Project_Management_System.Infrastructure.Repository;

namespace Project_Management_System.Application.Service;

public class TaskService : ITaskService
{
    private readonly IProjectRepository _projectRepository;
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository, IProjectRepository projectRepository)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
    }

    public async Task<TaskDto> CreateTaskAsync(string title, Guid projectId, Guid ownerUserId)
    {

        //1. Check if project already exists
        // Fetching the project by ID
        var project = await _projectRepository.GetProjectByIdAsync(projectId, ownerUserId);


        // Return Not found if project does not exist
        if (project is null)
            throw new ArgumentException("Failed to create task");


        // Check to make sure the project owner is the one creating the task
        if (project.OwnerUserId != ownerUserId)
            throw new ArgumentException("Failed to create task");

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = title,
            ProjectId = projectId,
            IsCompleted = false
        };

        await _taskRepository.AddTaskAsync(task);
        await _taskRepository.SaveChangesAsync();



        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            IsCompleted = task.IsCompleted
        };
    }


    public async Task<IReadOnlyList<TaskDto>> GetTasksByProjectAsync(Guid projectId, Guid ownerUserId)
    {
        var tasks = await _taskRepository.GetTasksByProjectIdAsync(projectId, ownerUserId);

        return tasks.Select(t => new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            IsCompleted = t.IsCompleted
        }).ToList();

    }

    public async Task<TaskDto?> GetTaskByIdAsync(Guid taskId, Guid projectId, Guid ownerUserId)
    {
        var task = await _taskRepository.GetTaskByIdAsync(taskId);

        if (task is null) return null;

        if (task.ProjectId != projectId || task.Project.OwnerUserId != ownerUserId)
            throw new ArgumentException("Not found!!");

        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            IsCompleted = task.IsCompleted
        };
    }


    public async Task<bool> DeleteTaskAsync(Guid taskId, Guid projectId, Guid ownerUserId)
    {
        var task = await _taskRepository.GetTaskByIdAsync(taskId);

        if (task is null) return false;

        if (task.ProjectId != projectId || task.Project.OwnerUserId != ownerUserId) return false;
            // throw new ArgumentException("Failed to perform action");

        await _taskRepository.DeleteTaskAsync(task);
        await _taskRepository.SaveChangesAsync();

        return true;
    }
}