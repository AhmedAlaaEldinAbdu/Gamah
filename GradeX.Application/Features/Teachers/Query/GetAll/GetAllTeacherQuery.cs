using GradeX.Application.Features.Teachers.Dto;

namespace GradeX.Application.Features.Teachers.Query.GetAll
{
    public class GetAllTeacherQuery : IRequest<ResponseResult<GetAllTeacherDto>> 
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Language { get; set; } = "ar";
        public Guid SchoolBranchid { get; set; }


    }
}
