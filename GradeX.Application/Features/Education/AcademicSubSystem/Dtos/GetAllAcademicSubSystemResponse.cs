using GradeX.Application.Features.Education.Grade.Dtos;
using GradeX.Infrastructure.Repostories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Dtos
{
    public class GetAllAcademicSubSystemResponse : PaginationResultDto
    {
        public List<AcademicSubSystemDto> AcademicSubSystemDto { get; set; } = new();
    }
}
