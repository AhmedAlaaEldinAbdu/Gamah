using GradeX.Infrastructure.Repostories;

namespace GradeX.Application.Features.Education.AcademicSystem.Dtos
{
    public class GetallAcademicSubSystemResponse :PaginationResultDto
    {
        public List<AcademicSubSystemResponse> AcademicSubSystemResponse { get; set; } = new List<AcademicSubSystemResponse>();

    }
}
