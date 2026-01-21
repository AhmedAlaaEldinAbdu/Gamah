

using GradeX.Application.Features.StudentDelegation.Dto;

namespace GradeX.Application.Features.StudentDelegation.Query.GetById
{
    public class GetStudentDelegationByIdQuery : IRequest<ResponseResult<StudentDelegationDto>>
    {
        public Guid Id { get; set; }

        public GetStudentDelegationByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
