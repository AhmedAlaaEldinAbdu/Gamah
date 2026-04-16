

namespace GradeX.Application.Features.School.Invoice.Query.GetInvoiceById
{
    public class GetInvoiceByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetInvoiceByIdQuery, ResponseResult<GetInvoiceByIdResponse>>
    {
        public async Task<ResponseResult<GetInvoiceByIdResponse>> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
        {
            var lang = request.Language?.ToLower();
            var entity = _unitOfWork.Repository<Domain.Entities.School.Invoice.Invoice>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .Select(x => new GetInvoiceByIdResponse()
                {
                    Id = request.Id,
                    DueDate = x.DueDate,
                    
                    SchoolBranchId = x.SchoolBranchId,
                    SchoolBranchNameAr = x.SchoolBranch.School.NameAr,
                    SchoolBranchNameEn = x.SchoolBranch.School.NameEn,
                    InvoiceDate = x.InvoiceDate,
                    TotalDiscount = x.TotalDiscount,
                    GradeId = x.GradeId,
                    GradeNameAr = x.Grade.NameAr,
                    GradeNameEn = x.Grade.NameEn,
                    InvoiceNumber = x.InvoiceNumber,
                    NetAmount = x.NetAmount,
                    //PaidAmount = x.PaidAmount,
                    PaymentMethodId = x.PaymentMethodId,
                    PaymentMethodNameAr = x.PaymentMethod.ArabicName,
                    PaymentMethodNameEn = x.PaymentMethod.EnglishName,
                    PaymentType = x.PaymentType,
                    CustomerId = x.CustomerId,
                    CustomerName = x.Customer.Name,
                    PhoneNumber = x.Customer.PhoneNumber,
                    ReceiptUrl = x.ReceiptUrl,
                    TaxPercentage = x.TaxPercentage,
                    ClassroomId = x.Customer.ClassroomId,
                    ClassroomNameAr = x.Customer.Classroom.Name,
                    ClassroomNameEn = x.Customer.Classroom.NameEn,
                    
                    Status = x.Status,
                    TotalAmount = x.TotalAmount,
                    Items = x.Items.Select(i => new InvoiceItemDto()
                    {
                        Id = i.Id,
                        Name = lang == "en" ? i.NameEn ?? "" : i.Name ?? "",
                        Amount = i.Amount,

                        //Discount = i.Discount,
                    }).ToList(),
                })
                .FirstOrDefault();
            if (entity == null)
            {
                return ResponseResult<GetInvoiceByIdResponse>.Error(_localizer["NOT_FOUND"]);
            }

            return ResponseResult<GetInvoiceByIdResponse>.Success(entity, _localizer["RETRIVED_SUCCESSFULLY"]);
        }
    }
}
