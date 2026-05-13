
using GradeX.Application.Features.StudentApplication.Dtos;

namespace GradeX.Application.Features.StudentApplications.Queries.GetMyStudentApplications
{
    public class GetMyStudentApplicationsQuery : IRequest<ResponseResult<GetMyStudentApplicationsDto>>
    {
       public GetMyStudentApplicationsRequest Request { get; set; }
    }
}