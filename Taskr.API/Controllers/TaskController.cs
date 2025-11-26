using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Taskr.Application.Commands.Tasks.AssignTask;
using Taskr.Application.Commands.Tasks.CreateTask;
using Taskr.Application.Commands.Tasks.DeleteTask;
using Taskr.Application.Commands.Tasks.UpdateTask;
using Taskr.Application.Commands.Tasks.UpdateTaskStatus;
using Taskr.Application.Common;
using Taskr.Application.DTOs;
using Taskr.Application.Queries.Tasks.GetAllTasks;
using Taskr.Application.Queries.Tasks.GetTaskById;
using Taskr.Application.Queries.Tasks.GetTaskByStatus;
using Taskr.Application.Queries.Tasks.GetTaskByUser;
using TaskStatus = Taskr.Domain.Enums.TaskStatus;

namespace Taskr.API.Controllers;

[ApiController]
[Route("api/tasks")]
[Authorize]
public class TaskController : ControllerBase
{
    private readonly IMediator _mediator;

    public TaskController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all tasks (paginated)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<TaskSummaryDto>>> GetAllTasks(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = new GetAllTasksQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Get task by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TaskDto>> GetTaskById(Guid id)
    {
        var query = new GetTaskByIdQuery { TaskId = id };
        var result = await _mediator.Send(query);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Get tasks by status (paginated)
    /// </summary>
    [HttpGet("status/{status}")]
    public async Task<ActionResult<PaginatedResponse<TaskSummaryDto>>> GetTasksByStatus(
        TaskStatus status,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = new GetTasksByStatusQuery
        {
            Status = status,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Get tasks assigned to a specific user (paginated)
    /// </summary>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<PaginatedResponse<TaskSummaryDto>>> GetTasksByUser(
        Guid userId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = new GetTasksByUserQuery
        {
            UserId = userId,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TaskDto>> CreateTask([FromBody] CreateTaskCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Update an existing task
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<TaskSummaryDto>> UpdateTask(Guid id, [FromBody] UpdateTaskCommand command)
    {
        command.TaskId = id;
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Update task status
    /// </summary>
    [HttpPatch("{id}/status")]
    public async Task<ActionResult<TaskSummaryDto>> UpdateTaskStatus(Guid id, [FromBody] UpdateTaskStatusCommand command)
    {
        command.TaskId = id;
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Assign task to a user
    /// </summary>
    [HttpPost("{id}/assign")]
    public async Task<ActionResult<TaskDto>> AssignTask(Guid id, [FromBody] AssignTaskCommand command)
    {
        command.TaskId = id;
        var result = await _mediator.Send(command);
        return Ok(result);
    }
    
    /// <summary>
    /// Delete a task
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTask(Guid id)
    {
        var command = new DeleteTaskCommand { TaskId = id };
        await _mediator.Send(command);
        return NoContent();
    }
}