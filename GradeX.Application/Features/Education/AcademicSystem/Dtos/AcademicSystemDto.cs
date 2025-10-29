namespace GradeX.Application.Features.Education.AcademicSystem.Dtos
{
    public class AcademicSystemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<Guid> SubSystemIds { get; set; } = new();
        public List<Guid> CountryIds { get; set; } = new();
    }
}
