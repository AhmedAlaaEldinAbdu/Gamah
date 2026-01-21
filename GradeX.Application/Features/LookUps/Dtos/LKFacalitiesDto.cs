namespace GradeX.Application.Features.LookUps.Dtos
{
    public class LKFacalitiesDto
    {
        public Guid Id { get; set; }
        public string ArabicName { get; set; }
        public string EnglishName { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
    }
}
