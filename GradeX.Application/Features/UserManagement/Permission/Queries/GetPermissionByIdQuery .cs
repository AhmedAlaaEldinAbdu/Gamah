using Ardalis.Result;
using AutoMapper;
using GradeX.Application.Common.Models;
using GradeX.Application.Features.UserManagement.Lookup.LKCountries.Dto;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GradeX.Application.Features.UserManagement.Permission.Queries;

public class GetPermissionByIdQuery : IRequest<Result< PermissionDto>>
{
    public Guid Id { get; set; }
}

public class GetPermissionByIdQueryHandler(IGradeXDbContext context, IMapper mapper ) : IRequestHandler<GetPermissionByIdQuery, Result<PermissionDto>>
{


    public async Task<Result<PermissionDto>> Handle(GetPermissionByIdQuery request, CancellationToken cancellationToken)
    {
        var permission = await context.Permissions.FindAsync(request.Id, cancellationToken);
        if (permission == null)
            return Result.Error("No permission found.");




        var newpermission = new PermissionDto
        {
            Id = permission.Id,
            Code = permission.code,
            ArabicName=permission.ArabicName,
            EnglishName=permission.EnglishName,
            Category = permission.Category.ToString()

        };
        return Result.Success(newpermission);

    }
}