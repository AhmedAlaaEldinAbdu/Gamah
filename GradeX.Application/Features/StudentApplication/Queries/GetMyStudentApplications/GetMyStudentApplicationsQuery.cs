
using GradeX.Application.Features.StudentApplication.Dtos;

namespace GradeX.Application.Features.StudentApplications.Queries.GetAll
{
    public class GetMyStudentApplicationsQuery : IRequest<ResponseResult<GetMyStudentApplicationsDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Language { get; set; } = "ar";



    }
}