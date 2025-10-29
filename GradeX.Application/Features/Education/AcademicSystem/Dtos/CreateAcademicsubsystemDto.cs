namespace GradeX.Application.Features.Education.AcademicSystem.Dtos
{
    public class CreateAcademicsubsystemDto
    {
        public string Name { get; set; }
        public List<Guid> SubSystemIds { get; set; } = new();
        public List<Guid> CountryIds { get; set; } = new();
    }
}
