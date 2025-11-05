namespace GradeX.Application.Features.Education.AcademicSystem.Dtos
{
    public class AcademicSystemDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public List<Guid> SubSystemIds { get; set; } = new();
        public List<Guid> CountryIds { get; set; } = new();
    }
}
