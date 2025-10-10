using GradeX.Application.Features.UserManagement.Permission.Dtos;
using GradeX.Domain.Enums;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;
using System.ComponentModel.DataAnnotations;


namespace GradeX.Application.Features.UserManagement.Permission.Commands.CreatePermission;

public class CreatePermissionCommand : IRequest<PermissionDto>
{
    [Required(ErrorMessage = "Name_Is_Required")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Permission_Category_Is_Required")]
    public Enums Category { get; set; }

}

public class CreatePermissionCommandHandler( IUnitOfWork context)
    : IRequestHandler<CreatePermissionCommand, PermissionDto>
{
    public async Task<PermissionDto> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = new Domain.Entities.UserManagement.Permission { Name = request.Name  , Category =request.Category};

        await context.Repository<Domain.Entities.UserManagement.Permission>().AddAsync(permission);
        await context.SaveChangesAsync();
        await context.CommitAsync();

        return new PermissionDto { Id = permission.Id, Category = permission.Category.ToString(), Name = permission.Name};
    }
}