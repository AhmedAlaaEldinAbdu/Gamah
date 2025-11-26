using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Teachers.Dto
{
    public class GetAllTeacherDto :PaginationResultDto
    {
        public List<GetTeacherByIdDto> Teachers { get; set; } = new List<GetTeacherByIdDto>();
    }
}
