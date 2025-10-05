using MediatR;
using GradeX.Domain.Enums;
using Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Features.UserManagement.Permission.Commands.UpdatePermission;

public class UpdatePermissionCommand : IRequest<bool>
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public PermissionCategory Category { get; set; }
}

public class UpdatePermissionCommandHandler(IGradeXDbContext context)
    : IRequestHandler<UpdatePermissionCommand, bool>
{
    public async Task<bool> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = await context.Permissions.FindAsync(request.Id);
        if (permission == null) throw new Exception("Permission not found");

        permission.Name = request.Name;
        permission.Category = request.Category;
        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}