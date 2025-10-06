using GradeX.Application.Features.UserManagement.Permission.Commands.UpdatePermission;
using GradeX.Domain.Enums;
using MediatR;
using Rega.GradeX.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.UserManagement.Permission.Commands.DeletePermission
{
    public class DeletePermissionCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }
    public class DeletePermissionCommandHandler(IGradeXDbContext context)
    : IRequestHandler<DeletePermissionCommand, bool>
    {
        public async Task<bool> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
        {
            var permission = await context.Permissions.FindAsync(request.Id);
            if (permission == null) throw new Exception("Permission_Not_Found");
            permission.IsDeleted = true;
            context.Permissions.Update(permission);
            await context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }

}
