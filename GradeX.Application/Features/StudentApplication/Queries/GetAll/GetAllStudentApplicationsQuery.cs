
using GradeX.Application.Features.StudentApplication.Queries.GetAll;

namespace GradeX.Application.Features.StudentApplications.Queries.GetAll
{
    public class GetAllStudentApplicationsQuery : IRequest<ResponseResult<GetAllStudentApplicationsResponse>>
    {
       public GetAllStudentApplicationsRequest Request { get; set; }

        public GetAllStudentApplicationsQuery(GetAllStudentApplicationsRequest request)
        {
            Request = request;
        }
    }
}