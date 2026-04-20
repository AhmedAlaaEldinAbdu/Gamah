
using GradeX.Application.Features.Student.Dtos;

namespace GradeX.Application.Features.Student.Queries.GetByFullName
{
    public class GetStudentByFullNameQuery : IRequest<ResponseResult<GetStudentByFullNameDto>>
    {
        public Guid SchoolBrancheId { get; set; }
        public string FullName { get; set; }
    }
}
