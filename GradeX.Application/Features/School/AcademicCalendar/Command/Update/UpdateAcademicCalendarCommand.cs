

using GradeX.Application.Features.School.AcademicCalendar.Dto;
using GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto;

namespace GradeX.Application.Features.School.AcademicCalendar.Command.Update
{
    public class UpdateAcademicCalendarCommand : IRequest<ResponseResult<AcademicCalendarDto>>
    {
        public UpdateAcademicCalendarCommand(Guid id, CreateAcademicCalendarDto request)
        {
            Id = id;
            Request = request;
        }

        public Guid Id { get; set; }
        public CreateAcademicCalendarDto Request { get; set; }
    }
}
