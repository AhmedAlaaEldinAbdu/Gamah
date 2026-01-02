
using GradeX.Application.Features.Student.StudentReminder.Dto;

namespace GradeX.Application.Features.Student.StudentReminder.Query.GetByStudentId
{
    public class GetStudentReminderByStudentIdQuery : IRequest<ResponseResult<GetStudentReminderByStudentIdResponse>>
    {
        public  Guid StudentId { get; set; }

        public GetStudentReminderByStudentIdQuery(Guid studentId)
        {
            StudentId = studentId;
        }
    }
}
