using Mapster;
using MediatR;
using Taskr.Application.Common;
using Taskr.Application.DTOs;
using Taskr.Domain.Interfaces;

namespace Taskr.Application.Queries.Comments.GetCommentsByTask;

public class GetCommentsByTaskQueryHandler : IRequestHandler<GetCommentsByTaskQuery, PaginatedResponse<CommentDto>>
{
    private readonly ICommentRepository _commentRepository;

    public GetCommentsByTaskQueryHandler(ICommentRepository commentRepository)
    {
        _commentRepository = commentRepository;
    }

    public async Task<PaginatedResponse<CommentDto>> Handle(GetCommentsByTaskQuery request, CancellationToken cancellationToken)
    {
        var paginatedComments = await _commentRepository.GetByTaskIdPaginatedAsync(
            request.TaskId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var dtos = paginatedComments.Comments.Adapt<List<CommentDto>>();

        return new PaginatedResponse<CommentDto>(
            dtos,
            paginatedComments.TotalCount,
            request.PageNumber,
            request.PageSize);
    }
}