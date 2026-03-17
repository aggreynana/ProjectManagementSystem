using Microsoft.EntityFrameworkCore;
using Project_Management_System.Application.Service;
using Project_Management_System.Domain.Entities;
using Project_Management_System.Infrastructure.Persistence;

namespace Project_Management_System.Infrastructure.Repository;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;
    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddProjectAsync(Project project)
    {
        // var checkProjectNameExist = await _context.Projects.FindAsync(project.Name);

        
        await _context.Projects.AddAsync(project);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteProjectAsync(Project project)
    {
        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
    }

    public async Task<Project?> GetProjectByIdAsync(Guid projectId, Guid ownerUserId)
    {
        return await _context.Projects.FirstOrDefaultAsync(p => p.Id == projectId && p.OwnerUserId == ownerUserId);
    }

    public async Task<IReadOnlyList<Project>> GetProjectsByOwnerIdAsync(Guid ownerUserId)
    {
        return await _context.Projects.Where(p => p.OwnerUserId == ownerUserId).ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
