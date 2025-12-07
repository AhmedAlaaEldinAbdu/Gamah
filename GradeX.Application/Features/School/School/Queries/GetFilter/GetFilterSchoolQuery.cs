namespace GradeX.Application.Features.School.School.Queries.GetFilter
{
    public class GetFilterSchoolQuery : IRequest<ResponseResult<List<GetFilterSchoolDto>>>
    {
        public string Language { get; set; } = "ar";

    }
}
