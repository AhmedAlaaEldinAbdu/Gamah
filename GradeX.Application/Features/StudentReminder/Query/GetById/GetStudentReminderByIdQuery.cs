using GradeX.Application.Features.StudentReminder.Dto;

namespace GradeX.Application.Features.StudentReminder.Query.GetById
{
    public class GetStudentReminderByIdQuery : IRequest<ResponseResult<StudentReminderDto>>
    {
        public Guid Id { get; set; }

        public GetStudentReminderByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
