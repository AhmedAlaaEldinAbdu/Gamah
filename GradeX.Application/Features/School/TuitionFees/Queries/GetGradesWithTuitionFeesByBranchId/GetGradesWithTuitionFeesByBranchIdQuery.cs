

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetGradesWithTuitionFeesByBranchId
{
    public class GetGradesWithTuitionFeesByBranchIdQuery : IRequest<ResponseResult<GetGradesWithTuitionFeesByBranchIdResponse>>
    {
        public GetGradesWithTuitionFeesByBranchIdRequest Dto { get; set; }

        public GetGradesWithTuitionFeesByBranchIdQuery(GetGradesWithTuitionFeesByBranchIdRequest dto)
        {
            Dto = dto;
        }
    }
}
