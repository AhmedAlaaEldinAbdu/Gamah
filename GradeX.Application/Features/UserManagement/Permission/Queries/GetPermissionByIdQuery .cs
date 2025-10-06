using AutoMapper;
using MediatR;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Features.UserManagement.Permission.Queries;

public class GetPermissionByIdQuery : IRequest<PermissionDto>
{
    public Guid Id { get; set; }
}

public class GetPermissionByIdQueryHandler(IGradeXDbContext context, IMapper mapper ) : IRequestHandler<GetPermissionByIdQuery, PermissionDto>
{


    public async Task<PermissionDto> Handle(GetPermissionByIdQuery request, CancellationToken cancellationToken)
    {
        var permission = await context.Permissions.FindAsync(request.Id, cancellationToken);
        if (permission == null) throw new Exception("Permission not found");


        return new PermissionDto
        {
            Id = permission.Id,
            Name = permission.Name,
            Category = permission.Category.ToString()

        };
    }
}