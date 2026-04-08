

namespace GradeX.Application.Features.School.Invoice.Query.GetAllInvoices
{
    public class GetAllInvoicesQuery : IRequest<ResponseResult<GetAllInvoicesResponse>>
    {
        public GetAllInvoicesQuery(Guid schoolBranchId, GetAllInvoicesRequest request)
        {
            SchoolBranchId = schoolBranchId;
            Request = request;
        }

        public Guid SchoolBranchId { get; set; }
        public GetAllInvoicesRequest Request { get; set; }
    }
}
