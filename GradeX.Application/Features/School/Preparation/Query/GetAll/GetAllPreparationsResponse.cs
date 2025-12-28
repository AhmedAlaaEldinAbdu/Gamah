

namespace GradeX.Application.Features.School.Preparation.Query.GetAll
{
    public class GetAllPreparationsResponse : PaginationResultDto
    {
        public List<Preparation.Dto.PreparationDto> Preparations { get; set; } = new List<Dto.PreparationDto>();
    }
}
