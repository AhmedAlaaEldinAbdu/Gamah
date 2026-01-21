

using GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto;

namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetAll
{
    public class GetAllAcademicCalendarsResponse : PaginationResultDto
    {
        public List<GetAllAcademicCalendarsDto> Calendars { get; set; } = new List<GetAllAcademicCalendarsDto>();

    }
}
