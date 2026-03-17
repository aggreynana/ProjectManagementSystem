using Microsoft.EntityFrameworkCore;
using Project_Management_System.Application.Interface;
using Project_Management_System.Domain.Entities;
using Project_Management_System.Infrastructure.Persistence;

namespace Project_Management_System.Infrastructure.Repository;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddTaskAsync(TaskItem task)
    {
        await _context.TaskItems.AddAsync(task);
    }

    public async Task DeleteTaskAsync(TaskItem task)
    {
        _context.TaskItems.Remove(task);
        await Task.CompletedTask;
    }

    public async Task<TaskItem?> GetTaskByIdAsync(Guid taskId)
    {
        return await _context.TaskItems.FirstOrDefaultAsync(t => t.Id == taskId);
    }

    public async Task<TaskItem?> GetTaskByProjectIdAndTitleAsync(Guid projectId, string title)
    {
        return await _context.TaskItems.FirstOrDefaultAsync(t => t.ProjectId == projectId && t.Title == title);
    }

     public async Task<IReadOnlyList<TaskItem>> GetTasksByProjectIdAsync(Guid ownerUserId, Guid projectId)
    {
        return await _context.TaskItems.Where(t => t.ProjectId == projectId && t.Project.OwnerUserId == ownerUserId).ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}