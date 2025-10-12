using Ardalis.Result;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using GradeX.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GradeX.Application.Features.UserManagement.Permission.Commands.UpdatePermission;

public class UpdatePermissionCommand  :IRequest<Result<PermissionDto>>
{
    public Guid Id { get; set; }
    public string Code { get; set; }
    public PermissionType Category { get; set; }
    public string ArabicName { get; set; }
    public string EnglishName { get; set; }
}

public class UpdatePermissionCommandHandler(IGradeXDbContext context)
    : IRequestHandler<UpdatePermissionCommand, Result<PermissionDto>>
{
    public async Task<Result<PermissionDto>> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = await context.Permissions.FindAsync(request.Id);

        permission.code = request.Code;
        permission.Category = request.Category;
        permission.EnglishName = request.EnglishName;
        permission.ArabicName = request.ArabicName;
        context.Permissions.Update(permission);
        await context.SaveChangesAsync(cancellationToken);

        var permissionDto = new PermissionDto
        {
            Id = permission.Id,
            Code = permission.code,
            ArabicName = permission.ArabicName,
            EnglishName = permission.EnglishName,
            Category = permission.Category.ToString()
        };

        return Ardalis.Result.Result.Success(permissionDto, "Updated_SUCCESSFULY");
    }
}