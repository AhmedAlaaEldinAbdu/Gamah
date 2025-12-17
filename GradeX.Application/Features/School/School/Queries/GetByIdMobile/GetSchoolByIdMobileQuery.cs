namespace GradeX.Application.Features.School.School.Queries.GetByIdMobile
{
    public class GetSchoolByIdMobileQuery : IRequest<ResponseResult<GetSchoolByIdMobileDto>>
    {
        public Guid SchoolBranchId { get; set; }
        public string Language { get; set; } = "ar";
    }
}
