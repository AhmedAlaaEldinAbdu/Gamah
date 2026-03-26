

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetGradesWithTuitionFeesByBranchId
{
    public class GetGradesWithTuitionFeesByBranchIdRequest
    {
        public Guid SchoolBrancheId { get; set; }
        public string? Search { get; set; }
    }
}
