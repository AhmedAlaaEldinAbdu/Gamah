using GradeX.Application.Features.StudentReminder.Dto;

namespace GradeX.Application.Features.StudentReminder.Query.GetByStudentId
{
    public class GetStudentReminderByStudentIdResponse
    {
        public List<StudentReminderDto> StudentReminders { get; set; }  =   new List<StudentReminderDto>();
    }
}
