

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetAllInstallment
{
    public class GetAllInstallmentQuery : IRequest<ResponseResult<GetAllInstallmentResponse>>
    {
        public GetAllInstallmentRequest Request { get; set; }

        public GetAllInstallmentQuery(GetAllInstallmentRequest request)
        {
            Request = request;
        }
    }
}
