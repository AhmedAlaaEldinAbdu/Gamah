
using GradeX.Application.Features.StudentHomework.Dto;

namespace GradeX.Application.Features.Student.StudentHomework.Query.GetByStudentId
{
    public class GetStudentHomeworkByStudentIdResponse 
    {
        public List<StudentHomeworkDto> StudentHomeworks { get; set; } = new List<StudentHomeworkDto>();
    }
}
