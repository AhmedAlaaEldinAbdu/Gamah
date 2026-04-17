


using GradeX.Application.Features.School.Invoice.Query.GetInvoiceById;
using GradeX.Infrastructure.Migrations;

namespace GradeX.Application.Features.School.Invoice.Query.GetAllInvoices
{
    public class GetAllInvoicesHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllInvoicesQuery, ResponseResult<GetAllInvoicesResponse>>
    {
        public async Task<ResponseResult<GetAllInvoicesResponse>> Handle(GetAllInvoicesQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = request.Request.Language?.ToLower();
            var list = _unitOfWork.Repository<Domain.Entities.School.Invoice.Invoice>()
                .GetAllAsTracking(x=> x.SchoolBranchId == request.SchoolBranchId 
                 &&(string.IsNullOrEmpty(request.Request.Search) || x.InvoiceNumber.Contains(request.Request.Search)  )
                 &&(request.Request.PaymentMethodId == null || x.PaymentMethodId == request.Request.PaymentMethodId  )
                 &&(request.Request.GradeId == null || x.GradeId == request.Request.GradeId  )
                 &&(request.Request.CustomerId == null || x.CustomerId == request.Request.CustomerId  )
                 , request.Request.PageIndex , request.Request.PageSize , ref pagination)
                 .Select(x=> new GetAllInvoicesDto(){
                     Id = x.Id,
                     InvoiceDate  = x.InvoiceDate,
                     GradeId= x.GradeId,
                     GradeNameAr = x.Grade.NameAr,
                     GradeNameEn = x.Grade.NameEn,
                     InvoiceNumber = x.InvoiceNumber,
                     TotalDiscount  = x.TotalDiscount,
                     NetAmount = x.NetAmount,
                     PaymentMethodId = x.PaymentMethodId,
                     PaymentMethodNameAr = x.PaymentMethod.ArabicName,
                     PaymentMethodNameEn = x.PaymentMethod.EnglishName,
                     ReceiptUrl = x.ReceiptUrl,
                     Status =x.Status,
                     PaymentType = x.PaymentType,
                     TaxPercentage = x.TaxPercentage,
                     CustomerId =x.CustomerId,
                     CustomerName = x.Customer.Name,
                     TotalAmount = x.TotalAmount,
                     Items = x.Items.Select(i => new InvoiceItemDto()
                     {
                         Id = i.Id,
                         Name  = lang == "en" ? i.NameEn ?? "" : i.Name ?? "",
                         Amount = i.Amount,

                         //Discount = i.Discount,
                     }).ToList(),


                 })
                .ToList();

            var response = new GetAllInvoicesResponse()
            {
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize =  pagination.PageSize,
                InvoicesDtos = list
            };

            return ResponseResult<GetAllInvoicesResponse>.Success(response, _localizer["RETRIVED_SUCCESSFULLY"]);
        }
    }
}
