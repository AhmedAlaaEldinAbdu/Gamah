namespace GradeX.Application.Features.Teachers.Query.AppConfig
{
    public class GetAppConfigQuery : IRequest<TeacherResponseResult<GetAppConfigResponse>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Language { get; set; } = "ar";
    }
}
