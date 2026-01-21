using GradeX.Infrastructure.Repostories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.UserManagement.Permission.Dtos
{
    public class GetAllPermissionDto :PaginationResultDto
    {
        public List<PermissionGroupDto> permissionGroupDtos {  get; set; } = new List<PermissionGroupDto>();
    }
}
