using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project_Management_System.Api.Extensions;
using Project_Management_System.Application.Interface;
using Project_Management_System.Application.DTO.RequestDTO;


namespace Project_Management_System.Api.Controller;

[Authorize]
[ApiController]
[Route("api/tasks")]
public class TaskServiceController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TaskServiceController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask(Guid projectId, [FromBody] CreateTaskRequestDto request)
    {
        var userId = User.GetUserId();

        var task = await _taskService.CreateTaskAsync(request.Title, userId, projectId);

        return CreatedAtAction(
            nameof(GetById),
            new { projectId = projectId, taskId = task.Id },
            task
        );
    }

    [HttpGet("{projectId:guid}")]
    public async Task<IActionResult> GetByProject(Guid projectId)
    {
        var userId = User.GetUserId();
        var tasks = await _taskService.GetTasksByProjectAsync(projectId, userId);
        return Ok(tasks);
    }

    [HttpGet("{projectId:guid}/{taskId:guid}")]
    public async Task<IActionResult> GetById(Guid projectId, Guid taskId)
    {
        var userId = User.GetUserId();
        var task = await _taskService.GetTaskByIdAsync(taskId, userId, projectId);
        return Ok(task);


    }

    [HttpDelete("{projectId:guid}/{taskId:guid}")]
    public async Task<IActionResult> DeleteTask(Guid projectId, Guid taskId)
    {
        var userId = User.GetUserId();
        var result = await _taskService.DeleteTaskAsync(taskId, projectId, userId);
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }

}

