using MediatR;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using Rega.GradeX.Application.Common.Interfaces;


namespace GradeX.Application.Features.UserManagement.Permission.Commands.CreatePermission;

public class CreatePermissionCommand : IRequest<PermissionDto>
{
    public string Name { get; set; }
}

public class CreatePermissionCommandHandler(IGradeXDbContext context)
    : IRequestHandler<CreatePermissionCommand, PermissionDto>
{
    public async Task<PermissionDto> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = new Domain.Entities.UserManagement.Permission { Name = request.Name };
        context.Permissions.Add(permission);
        await context.SaveChangesAsync(cancellationToken);

        return new PermissionDto { Id = permission.Id, Category = permission.Category.ToString(), Name = permission.Name};
    }
}