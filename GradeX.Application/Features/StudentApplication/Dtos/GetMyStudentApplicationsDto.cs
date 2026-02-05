

namespace GradeX.Application.Features.StudentApplication.Dtos
{
    public class GetMyStudentApplicationsDto : PaginationResultDto
    {
        public List<StudentApplicationDto> StudentApplicationDto { get; set; } = new List<StudentApplicationDto>();
    }
}
