using Mapster;
using MediatR;
using Taskr.Application.DTOs;
using Taskr.Domain.Entities;
using Taskr.Domain.Interfaces;

namespace Taskr.Application.Commands.Tasks.AssignTask;

public class AssignTaskCommandHandler : IRequestHandler<AssignTaskCommand, TaskDto>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AssignTaskCommandHandler(
        ITaskRepository taskRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _taskRepository = taskRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<TaskDto> Handle(AssignTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
        if (task == null)
            throw new InvalidOperationException($"Task with ID {request.TaskId} not found");

        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
            throw new InvalidOperationException($"User with ID {request.UserId} not found");

        var assignment = await _taskRepository.GetAssignmentAsync(request.TaskId, request.UserId, cancellationToken);

        if (assignment != null && assignment.IsActive)
        {
            assignment.UnassignedAt = DateTime.UtcNow;
            assignment.UpdatedAt = DateTime.UtcNow;
        }
        else if (assignment != null && !assignment.IsActive)
        {
            assignment.AssignedAt = DateTime.UtcNow;
            assignment.UnassignedAt = null;
            assignment.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            var newAssignment = new TaskAssignment
            {
                TaskId = request.TaskId,
                UserId = request.UserId,
                AssignedAt = DateTime.UtcNow
            };
        
            await _taskRepository.AddAssignmentAsync(newAssignment, cancellationToken);
        }
    
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
        return task.Adapt<TaskDto>();
    }
}
