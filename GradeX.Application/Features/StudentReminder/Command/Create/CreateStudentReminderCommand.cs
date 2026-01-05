using GradeX.Application.Features.StudentReminder.Dto;

namespace GradeX.Application.Features.StudentReminder.Command.Create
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
