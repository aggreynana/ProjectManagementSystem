using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Project_Management_System.Api.Extensions;
using Project_Management_System.Application.DTO.RequestDTO;
using Project_Management_System.Application.Interface;
using Project_Management_System.Domain.Entities;

namespace Project_Management_System.Controller;

[Authorize]
[ApiController]
[Microsoft.AspNetCore.Components.Route("api/projects")]
public class ProjectServiceController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectServiceController(IProjectService projectService)
    {
        _projectService = projectService;
    }


    [HttpPost]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectResquestDto request)
    {
        var userId = User.GetUserId();

        var project = await _projectService.CreateProjectAsync(userId, request.Name);

        return CreatedAtAction(nameof(GetById), new { id = project.Id }, request.Name);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = User.GetUserId();

        var projects = await _projectService.GetProjectsAsync(userId);

        return Ok(projects);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = User.GetUserId();

        var project = await _projectService.GetProjectByIdAsync(id, userId);

        if (project == null)
        {
            return NotFound();
        }

        return Ok(project);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteProject(Guid id)
    {
        var userId = User.GetUserId();

        var project = await _projectService.GetProjectByIdAsync(id, userId);

        if (project == null)
        {
            return NotFound();
        }

        await _projectService.DeleteProjectAsync(id, userId);

        return NoContent();
    }
}
