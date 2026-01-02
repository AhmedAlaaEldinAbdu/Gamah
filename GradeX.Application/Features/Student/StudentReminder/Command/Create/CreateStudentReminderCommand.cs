

using GradeX.Application.Features.Student.StudentReminder.Dto;

namespace GradeX.Application.Features.Student.StudentReminder.Command.Create
{
    public class CreateStudentReminderCommand : IRequest<ResponseResult<StudentReminderDto>>
    {
        public CreateStudentReminderDto Dto { get; set; }

        public CreateStudentReminderCommand(CreateStudentReminderDto dto)
        {
            Dto = dto;
        }
    }
}
