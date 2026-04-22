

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
                    SchoolBranchName = lang == "en" ? x.SchoolBranch.School.NameEn ?? "" : x.SchoolBranch.School.NameAr ?? "",                   
                    InvoiceDate = x.InvoiceDate,
                    TotalDiscount = x.TotalDiscount,
                    GradeId = x.GradeId,
                    GradeName = lang == "en"? x.Grade.NameEn : x.Grade.NameAr,
                    InvoiceNumber = x.InvoiceNumber,
                    NetAmount = x.NetAmount,
                    //PaidAmount = x.PaidAmount,
                    PaymentMethodId = x.PaymentMethodId,
                    PaymentMethodName = lang == "en"? x.PaymentMethod.EnglishName : x.PaymentMethod.ArabicName,
                    PaymentType = x.PaymentType,
                    CustomerId = x.CustomerId,
                    CustomerName = x.Customer.Name,
                    PhoneNumber = x.Customer.PhoneNumber,
                    ReceiptUrl = x.ReceiptUrl,
                    TaxPercentage = x.TaxPercentage,
                    ClassroomId = x.Customer.ClassroomId,
                    ClassroomName = lang == "en"? x.Customer.Classroom.NameEn: x.Customer.Classroom.Name,
                    
                    Status = x.Status,
                    TotalAmount = x.TotalAmount,
                    Items = x.Items.Select(i => new InvoiceItemDto()
                    {
                        Id = i.Id,
                        Name = lang == "en" ? i.NameEn ?? "" : i.Name ?? "",
                        Amount = i.Amount,

                        //Discount = i.Discount,
                    }).ToList(),
                    SchoolInfo = new SchoolInfo()
                    {
                        WebSite = x.SchoolBranch.School.WebSite,
                        PhoneNumber = x.SchoolBranch.School.PhoneNumber,
                        CommunicationOfficer = x.SchoolBranch.School.CommunicationOfficer,
                        Email = x.SchoolBranch.School.Email,
                        LandlineNumber = x.SchoolBranch.School.LandlineNumber,
                        buildingNumber = x.SchoolBranch.buildingNumber,
                        City = x.SchoolBranch.City,
                        CodeSchoolCity = x.SchoolBranch.CodeSchoolCity,
                        Neighborhood = x.SchoolBranch.Neighborhood,
                        Region = x.SchoolBranch.Region,
                        Street = x.SchoolBranch.Street,
                        TaxNumber = x.SchoolBranch.School.TaxNumber,
                    }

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
