using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Taskr.Application.Commands.Comments.AddComment;
using Taskr.Application.Commands.Comments.DeleteCommand;
using Taskr.Application.Commands.Comments.UpdateComment;
using Taskr.Application.Common;
using Taskr.Application.DTOs;
using Taskr.Application.Queries.Comments.GetCommentById;
using Taskr.Application.Queries.Comments.GetCommentsByTask;

namespace Taskr.API.Controllers;

[ApiController]
[Route("api/comments")]
[Authorize]
public class CommentController : ControllerBase
{
    private readonly IMediator _mediator;

    public CommentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get comment by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<CommentDto>> GetCommentById(Guid id)
    {
        var query = new GetCommentByIdQuery { CommentId = id };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Get all comments for a task
    /// </summary>
    [HttpGet("task/{taskId}")]
    public async Task<ActionResult<PaginatedRequest>> GetCommentsByTask(
        Guid taskId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = new GetCommentsByTaskQuery
        {
            TaskId = taskId,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Add a comment to a task (uses current logged-in user)
    /// </summary>
    [HttpPost("task/{taskId}")]
    public async Task<ActionResult<CommentDto>> AddComment(Guid taskId, [FromBody] AddCommentCommand command)
    {
        command.TaskId = taskId;
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Update a comment
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<CommentDto>> UpdateComment(Guid id, [FromBody] UpdateCommentCommand command)
    {
        command.CommentId = id;
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Delete a comment
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteComment(Guid id)
    {
        var command = new DeleteCommentCommand { CommentId = id };
        await _mediator.Send(command);
        return NoContent();
    }
}