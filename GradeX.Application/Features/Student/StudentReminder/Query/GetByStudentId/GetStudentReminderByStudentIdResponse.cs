

using GradeX.Application.Features.Student.StudentReminder.Dto;

namespace GradeX.Application.Features.Student.StudentReminder.Query.GetByStudentId
{
    public class GetStudentReminderByStudentIdResponse
    {
        public List<StudentReminderDto> StudentReminders { get; set; }  =   new List<StudentReminderDto>();
    }
}
