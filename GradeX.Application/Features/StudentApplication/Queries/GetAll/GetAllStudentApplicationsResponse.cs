
namespace GradeX.Application.Features.StudentApplication.Queries.GetAll
{
    public class GetAllStudentApplicationsResponse : PaginationResultDto
    {
        public List<GetAllStudentApplicationDto> ApplicationDtos { get; set; } = new List<GetAllStudentApplicationDto>();
    }
}
