

namespace GradeX.Application.Features.LookUps.Dtos
{
    public class GetLKFacilityByIdMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        
    }
}
