using GradeX.Application.Features.Teachers.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Teachers.Query.GetById
{
    public class GetTeacherByIdQuery :  IRequest<ResponseResult<GetTeacherByIdDto>>
    {
        public Guid Id { get; set; }
        public string Language { get; set; } = "ar";
    }
}
