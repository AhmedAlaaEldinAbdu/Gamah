using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.LookUps.Dtos
{
    public class CreateLKFacilitiesDto
    {
        public string ArabicName { get; set; } = string.Empty;
        public string EnglishName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public IFormFile? ImageUrl { get; set; }
        public bool IsSeed { get; set; } 
        }
}
