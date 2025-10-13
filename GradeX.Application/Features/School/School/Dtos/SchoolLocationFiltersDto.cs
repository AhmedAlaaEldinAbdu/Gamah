namespace GradeX.Application.Features.School.School.Dtos
{
    public class SchoolLocationFiltersDto
    {
        public Guid CountryId { get; set; }
        public string CountryName { get; set; }
        public List<string> Regions { get; set; } = new();
        public List<string> Neighborhoods { get; set; } = new();
    }
}
