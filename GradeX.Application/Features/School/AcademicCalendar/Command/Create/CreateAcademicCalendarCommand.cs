

using GradeX.Application.Features.School.AcademicCalendar.Dto;
using GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto;

namespace GradeX.Application.Features.School.AcademicCalendar.Command.Create
{
    public class CreateAcademicCalendarCommand : IRequest<ResponseResult<AcademicCalendarDto>>
    {
        public CreateAcademicCalendarDto Request { get; set; }

        public CreateAcademicCalendarCommand(CreateAcademicCalendarDto request)
        {
            Request = request;
        }
    }
}
