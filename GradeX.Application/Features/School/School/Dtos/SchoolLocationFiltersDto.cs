namespace GradeX.Application.Features.School.School.Dtos
{
    public class SchoolLocationFiltersDto
    {
        public List<string> Regions { get; set; } = new();
        public List<string> Neighborhoods { get; set; } = new();
    }
}
