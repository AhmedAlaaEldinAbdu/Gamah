namespace GradeX.Application.Features.Teachers.Query.AppConfigUniversity
{
    public class AppConfigUniversityResponse
    {
        public List<AppConfigUniversityDto> Universities { get; set; }
    }

    public class AppConfigUniversityDto
    {
        public Guid LKUniversityId { get; set; }
        public string UniversityName { get; set; }
    }
}
