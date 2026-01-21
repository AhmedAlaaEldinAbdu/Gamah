using GradeX.Application.Features.Teachers.TeacherAssignment.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Teachers.TeacherAssignment.Queries.GetAllTeacherClass
{
   public  class GetAllTeacherClassQuery : IRequest<ResponseResult<GetAllTeacherClassDto>>
    {
        public Guid TeacherId { get; set; }
        public string GradeName { get; set; }
        public string ClassName { get; set; }


    }
}
