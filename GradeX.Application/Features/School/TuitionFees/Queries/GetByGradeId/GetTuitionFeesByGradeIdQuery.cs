

using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetByGradeId
{
    public class GetTuitionFeesByGradeIdQuery : IRequest<ResponseResult<GetTuitionFeesByGradeIdDto>>
    {
        public Guid SchoolBrancheId { get; set; }
        public string? search {  get; set; }
        public Guid GradeId { get; set; }
        public string Language { get; set; } = "ar";
    }
}
