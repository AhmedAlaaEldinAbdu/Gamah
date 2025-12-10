using GradeX.Application.Features.Education.Classroom.Dtos.Mobile;

namespace GradeX.Application.Features.Education.Classroom.Queries.GetAllMobile
{
    public class GetAllClassroomMobileQuery : IRequest<ResponseResult<GetAllClassroomMobileDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Name { get; set; }
        public Guid? AcademicSystemId { get; set; }
        public Guid? GradeId { get; set; }
        public string? Language { get; set; } = "ar";
    }
}
