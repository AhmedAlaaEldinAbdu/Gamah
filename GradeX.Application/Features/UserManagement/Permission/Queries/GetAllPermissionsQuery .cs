using Ardalis.Result;
using GradeX.Application.Features.UserManagement.Permission.Dtos;

namespace GradeX.Application.Features.UserManagement.Permission.Queries;

public class GetAllPermissionsQuery : IRequest<Result<GetAllPermissionDto>>
{
    public string SearchName { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }

    public PermissionScope PermissionScope { get; set; }
}

public class GetAllPermissionsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetAllPermissionsQuery, Result<GetAllPermissionDto>>
{

    public async Task<Result<GetAllPermissionDto>> Handle(GetAllPermissionsQuery request, CancellationToken cancellationToken)
    {
        var pagination = new PaginationResultDto();

        var permission = unitOfWork.Repository<Domain.Entities.UserManagement.Permission>()
            .GetAllAsTracking(
            x =>x.Scope == request.PermissionScope &&
            (string.IsNullOrEmpty(request.SearchName) ||
            x.ArabicName.Contains(request.SearchName) ||
            x.EnglishName.Contains(request.SearchName)),
            request.PageIndex, request.PageSize, ref pagination)
            .GroupBy(x => x.Category)
            .Select(g => new PermissionGroupDto
            {
                Module = g.Key.ToString(),
                Permissions = g.Select(p => new PermissionDto { Code = p.code, Id = p.Id, Category = p.Category.ToString(), ArabicName = p.ArabicName, EnglishName = p.EnglishName }).ToList()
            })
            .ToList();

        var respone = new GetAllPermissionDto
        {
            permissionGroupDtos = permission,
            PageIndex = pagination.PageIndex,
            PageSize = pagination.PageSize,
            TotalPages = pagination.TotalPages,
            TotalItems = pagination.TotalItems,
        };

        return Result.Success(respone, "PERMISSION_RETRIEVED_SUCCESSFULLY");
    }
}