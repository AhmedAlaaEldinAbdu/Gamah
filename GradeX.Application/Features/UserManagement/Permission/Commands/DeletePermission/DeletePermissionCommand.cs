using Ardalis.Result;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GradeX.Application.Features.UserManagement.Permission.Commands.DeletePermission
{
    public class DeletePermissionCommand : IRequest<Result<Guid>>
    {
        public Guid Id { get; set; }
    }
    public class DeletePermissionCommandHandler(IGradeXDbContext context)
    : IRequestHandler<DeletePermissionCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
        {
            var permission = await context.Permissions.FindAsync(request.Id);
            if (permission == null)
                Result.Error("NOT_FOUND");
            context.Permissions.Remove(permission);
            await context.SaveChangesAsync(cancellationToken);

            return Ardalis.Result.Result.Success(request.Id, "DELETED_SUCCESSFULY");
        }
    }

}
