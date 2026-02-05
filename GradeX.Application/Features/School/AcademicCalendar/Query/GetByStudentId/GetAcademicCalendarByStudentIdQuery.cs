

namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetByStudentId
{
    public class GetAcademicCalendarByStudentIdQuery : IRequest<ResponseResult<GetAcademicCalendarByStudentIdResponse>>
    {
        public Guid StudentId { get; set; }

        public GetAcademicCalendarByStudentIdQuery(Guid studentId)
        {
            StudentId = studentId;
        }
    }
}
