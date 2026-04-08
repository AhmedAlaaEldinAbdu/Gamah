


namespace GradeX.Application.Features.School.Invoice.Query.GetAllInvoiceNumbers
{
    public class GetAllInvoiceNumbersHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllInvoiceNumbersQuery, ResponseResult<GetAllInvoiceNumbersResponse>>
    {
        public async Task<ResponseResult<GetAllInvoiceNumbersResponse>> Handle(GetAllInvoiceNumbersQuery request, CancellationToken cancellationToken)          
        {
            var pagination = new PaginationResultDto();
            var list= _unitOfWork.Repository<Domain.Entities.School.Invoice.Invoice>()
                .GetAllAsNoTracking(x=> x.SchoolBranchId == request.Request.SchoolBranchId , request.Request.PageNumber , request.Request.PageSize  , ref pagination)
                .Select(x=> new GetAllInvoiceNumbersDto()
                {
                    InvoiceId = x.Id,
                    InvoiceNumber = x.InvoiceNumber,
                })
                .ToList();

            var response = new GetAllInvoiceNumbersResponse()
            {
                PageSize = pagination.PageSize,
                PageIndex = pagination.PageIndex,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                invoiceNumbersDtos = list
            };

            return ResponseResult<GetAllInvoiceNumbersResponse>.Success(response, _localizer["RETRIVED_SUCCESSFULLY"]);
        }
    }
}
