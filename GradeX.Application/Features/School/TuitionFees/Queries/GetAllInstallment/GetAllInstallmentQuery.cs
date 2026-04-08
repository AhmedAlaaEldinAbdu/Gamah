

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetAllInstallment
{
    public class GetAllInstallmentQuery : IRequest<ResponseResult<GetAllInstallmentResponse>>
    {
        public Guid SchoolBranchId { get; set; }
        public GetAllInstallmentRequest Request { get; set; }

        public GetAllInstallmentQuery(GetAllInstallmentRequest request, Guid schoolBranchId)
        {
            Request = request;
            SchoolBranchId = schoolBranchId;
        }
    }
}
