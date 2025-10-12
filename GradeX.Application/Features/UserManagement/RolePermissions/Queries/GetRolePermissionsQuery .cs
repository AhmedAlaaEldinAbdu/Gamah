using Ardalis.Result;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using GradeX.Application.Features.UserManagement.RolePermissions.Dtos;
using GradeX.Infrastructure.Repostories;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace GradeX.Application.Features.UserManagement.RolePermissions.Queries;

public class GetRolePermissionsQuery : IRequest<Result< GetRolePermissionsDto>>
{
    public string RoleId { get; set; }
    public int pageindex { get; set; }
    public int pageSize { get; set; }
}

public class GetRolePermissionsQueryHandler(IUnitOfWork unitOfWork,IMapper mapper) : IRequestHandler<GetRolePermissionsQuery, Result<GetRolePermissionsDto>>
{
 

    public async Task<Result<GetRolePermissionsDto>> Handle(GetRolePermissionsQuery request, CancellationToken cancellationToken)
    {
        var pagination = new PaginationResultDto();

        var permission = unitOfWork.Repository<Domain.Entities.UserManagement.RolePermission>()
            .GetAllAsTracking(x=>x.RoleId==request.RoleId,request.pageindex,request.pageSize,ref pagination )
            .Select(x=> new PermissionDto
            {
                Id = x.Id,
                ArabicName=x.Permission.ArabicName,
                EnglishName=x.Permission.EnglishName,
                Category=x.Permission.Category.ToString(),
                Code=x.Permission.code,
            })
            .ToList();
        if (permission != null || !permission.Any())
        {
            return Result.Error("PERMISSION_NOT_FOUNF");

        }
        var respone = new GetRolePermissionsDto

        {
            GetPermissionDtos = permission,
            PageIndex = pagination.PageIndex,
            PageSize = pagination.PageSize,
            TotalPages = pagination.TotalPages,
            TotalItems = pagination.TotalItems,


        };
        return Result.Success(respone,"PERMISSION_RETRIEVED_SUCCESSFULLY");


    }
}