using GradeX.Application.Features.Education.AcademicSubSystem.Dtos;
using GradeX.Application.Features.Parent.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Queries.GetAcadimicandstage
{
    public class GetAcadimicandstageQuery : IRequest<ResponseResult<AcadimicandstageDto>>
    {
        public string Language { get; set; } = "ar";
    }

}