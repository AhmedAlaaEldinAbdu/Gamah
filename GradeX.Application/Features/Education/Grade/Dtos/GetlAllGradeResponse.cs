using GradeX.Infrastructure.Repostories;

namespace GradeX.Application.Features.Education.Grade.Dtos
{
    public class GetlAllGradeResponse : PaginationResultDto
    {
        public List<GetAllGradeDto> gradeDtos { get; set; } = new List<GetAllGradeDto>();
    }
}
