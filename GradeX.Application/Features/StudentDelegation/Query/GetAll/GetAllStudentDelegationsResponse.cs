
using GradeX.Application.Features.StudentDelegation.Dto;

namespace GradeX.Application.Features.StudentDelegation.Query.GetAll
{
    public class GetAllStudentDelegationsResponse : PaginationResultDto
    {
        public List<StudentDelegationDto> StudentDelegations { get; set; } = new List<StudentDelegationDto>();
    }
}
