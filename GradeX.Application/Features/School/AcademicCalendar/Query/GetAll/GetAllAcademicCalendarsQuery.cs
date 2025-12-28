
namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetAll
{
    public class GetAllAcademicCalendarsQuery : IRequest<ResponseResult<GetAllAcademicCalendarsResponse>>
    {
        public GetAllAcademicCalendarsQuery(Guid schoolBranchId, GetAllAcademicCalendarsRequest request)
        {
            SchoolBranchId = schoolBranchId;
            Request = request;
        }

        public Guid SchoolBranchId { get; set; }
        public GetAllAcademicCalendarsRequest Request { get; set; }
    }
}
