using Ardalis.Result;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using GradeX.Domain.Enums;


namespace GradeX.Application.Features.UserManagement.Permission.Commands.CreatePermission;

public class CreatePermissionCommand :IRequest<Result<PermissionDto>>
{
    public string code { get; set; }
    public PermissionType Category { get; set; }
    public string ArabicName { get; set; }
    public string EnglishName { get; set; }

}

public class CreatePermissionCommandHandler( IUnitOfWork context)
    : IRequestHandler<CreatePermissionCommand, Result<PermissionDto>>
{
    public async Task<Result<PermissionDto>> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = new Domain.Entities.UserManagement.Permission 
        { 
            code = request.code  ,
            Category =request.Category,
            ArabicName = request.ArabicName ,
            EnglishName = request.EnglishName    
        };

        await context.Repository<Domain.Entities.UserManagement.Permission>().AddAsync(permission);
        await context.SaveChangesAsync();
        await context.CommitAsync();
        var permissionDto = new PermissionDto
        {
            Id = permission.Id,
            Code = permission.code,
            ArabicName = permission.ArabicName,
            EnglishName = permission.EnglishName,
            Category = permission.Category.ToString()
        };

        return Ardalis.Result.Result.Success(permissionDto, "ADDED_SUCCESSFULY");
    }
}