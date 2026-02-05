namespace GradeX.Application.Features.Teachers.Query.AppConfigUniversity
{
    public class AppConfigUniversityQuery : IRequest<TeacherResponseResult<AppConfigUniversityResponse>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public Guid? CountrtyId { get; set; }
        public string Language { get; set; } = "ar";
    }
}
