using GradeX.Application.Features.Teachers.Dto;

namespace GradeX.Application.Features.Teachers.Command.Edit
{
    public class EditTeacherCommand : IRequest<TeacherResponseResult<GetTeacherByIdDto>>
    {
        public EditTeacherCommand(Guid id, EditTeacherDto dto)
        {
            Id = id;
            Dto = dto;
        }

        public Guid Id { get; set; }
        public EditTeacherDto Dto { get; set; }
    }
}
