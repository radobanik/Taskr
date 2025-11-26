using Mapster;
using MediatR;
using Taskr.Application.DTOs;
using Taskr.Domain.Entities;
using Taskr.Domain.Interfaces;

namespace Taskr.Application.Commands.Comments.AddComment;

public class AddCommentCommandHandler : IRequestHandler<AddCommentCommand, CommentDto>
{
    private readonly ITaskRepository _taskRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public AddCommentCommandHandler(
        ITaskRepository taskRepository,
        ICommentRepository commentRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _taskRepository = taskRepository;
        _commentRepository = commentRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<CommentDto> Handle(AddCommentCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId, cancellationToken);
        if (task == null)
            throw new InvalidOperationException($"Task with ID {request.TaskId} not found");

        var user = await _userRepository.GetByIdAsync(_currentUser.UserId, cancellationToken);
        if (user == null)
            throw new InvalidOperationException($"User with ID {_currentUser.UserId} not found");
        
        var comment = new Comment
        {
            TaskId = request.TaskId,
            AuthorId = _currentUser.UserId,
            Content = request.Content,
        };
        
        await _commentRepository.AddAsync(comment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return comment.Adapt<CommentDto>();
    }
}