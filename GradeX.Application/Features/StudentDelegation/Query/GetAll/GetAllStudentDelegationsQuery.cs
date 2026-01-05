

namespace GradeX.Application.Features.StudentDelegation.Query.GetAll
{
    public class GetAllStudentDelegationsQuery : IRequest<ResponseResult<GetAllStudentDelegationsResponse>>
    {
        public Guid StudentId { get; set; }
        public GetAllStudentDelegationsRequest Request { get; set; }

        public GetAllStudentDelegationsQuery(GetAllStudentDelegationsRequest request, Guid studentId)
        {
            Request = request;
            StudentId = studentId;
        }
    }
}
