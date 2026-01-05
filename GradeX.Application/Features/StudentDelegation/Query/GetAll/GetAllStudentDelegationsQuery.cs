

namespace GradeX.Application.Features.StudentDelegation.Query.GetAll
{
    public class GetAllStudentDelegationsQuery : IRequest<ResponseResult<GetAllStudentDelegationsResponse>>
    {
        public GetAllStudentDelegationsRequest Request { get; set; }

        public GetAllStudentDelegationsQuery(GetAllStudentDelegationsRequest request)
        {
            Request = request;
        }
    }
}
