
using GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto;

namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetById
{
    public class GetAcademicCalendarByIdQuery : IRequest<ResponseResult<AcademicCalendarDto>>
    {
        public Guid Id { get; set; }

        public GetAcademicCalendarByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
