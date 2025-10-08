using GradeX.Infrastructure.Repostories;

namespace GradeX.Application.Features.Education.Grade.Dtos
{
    public class GetlAllGradeResponse : PaginationResultDto
    {
        public List<GradeDto> gradeDtos = new List<GradeDto>();
    }
}
