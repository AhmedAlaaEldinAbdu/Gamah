using GradeX.Application.Features.UserManagement.Permission.Dtos;
using GradeX.Infrastructure.Repostories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.UserManagement.RolePermissions.Dtos
{
    public class GetRolePermissionsDto :PaginationResultDto
    {
        public List<PermissionDto> GetPermissionDtos {  get; set; } = new List<PermissionDto>();
    }
}
