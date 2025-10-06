using GradeX.Application.Features.UserManagement.Permission.Dtos;
using GradeX.Domain.Enums;
using MediatR;
using Rega.GradeX.Application.Common.Interfaces;
using System.ComponentModel.DataAnnotations;


namespace GradeX.Application.Features.UserManagement.Permission.Commands.CreatePermission;

public class CreatePermissionCommand : IRequest<PermissionDto>
{
    [Required(ErrorMessage = "Name_Is_Required")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Permission_Category_Is_Required")]
    public PermissionCategory Category { get; set; }

}

public class CreatePermissionCommandHandler(IGradeXDbContext context)
    : IRequestHandler<CreatePermissionCommand, PermissionDto>
{
    public async Task<PermissionDto> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = new Domain.Entities.UserManagement.Permission { Name = request.Name  , Category =request.Category};
        context.Permissions.Add(permission);
        await context.SaveChangesAsync(cancellationToken);

        return new PermissionDto { Id = permission.Id, Category = permission.Category.ToString(), Name = permission.Name};
    }
}