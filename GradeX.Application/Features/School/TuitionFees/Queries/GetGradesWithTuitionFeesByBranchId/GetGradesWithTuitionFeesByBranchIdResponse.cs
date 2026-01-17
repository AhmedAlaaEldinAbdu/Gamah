

using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetGradesWithTuitionFeesByBranchId
{
    public class GetGradesWithTuitionFeesByBranchIdResponse 
    {
        public List<GetTuitionFeesByGradeIdDto> GradesWithTuitionFees { get; set; } = new List<GetTuitionFeesByGradeIdDto>();
    }
}
