
namespace GradeX.Application.Features.StudentApplications.Queries.GetAll
{
    public class GetAllStudentApplicationsQuery : IRequest<ResponseResult<GetAllStudentApplicationDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}