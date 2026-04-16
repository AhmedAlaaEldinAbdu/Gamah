


using GradeX.Application.Features.School.Invoice.Query.GetInvoiceById;
using GradeX.Application.Features.School.Preparation.Query.GetById;

namespace GradeX.Application.Features.School.Invoice.Command.Create
{
    public class CreateInvoiceHandler (IUnitOfWork _unitOfWork , IStringLocalizer<SharedResource> _localizer , IMediator _mediator)
        : IRequestHandler<CreateInvoiceCommand, ResponseResult<GetInvoiceByIdResponse>>
    {
        public async Task<ResponseResult<GetInvoiceByIdResponse>> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
        {
            var customer = _unitOfWork.Repository<Domain.Entities.Customers.Customer>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == request.Request.CustomerId).FirstOrDefault();
            var DueDate = _unitOfWork.Repository<Domain.Entities.School.Installment>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == request.Request.InstallmentId).Select(x=> x.DueDate).FirstOrDefault();

            var dto = request.Request;
            var entity = new Domain.Entities.School.Invoice.Invoice();

            var lastInvoiceNumber = _unitOfWork.Repository<Domain.Entities.School.Invoice.Invoice>()
                .GetAllAsNoTracking(x=> !x.IsDeleted)
                .OrderByDescending(x => x.Created) // أو حسب الـ Id
                .Select(x => x.InvoiceNumber)
                .FirstOrDefault();

            int nextNumber = 1;

            if (!string.IsNullOrEmpty(lastInvoiceNumber))
            {
                // نشيل الـ #
                var numericPart = lastInvoiceNumber.Replace("#", "");

                if (int.TryParse(numericPart, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            // نرجع نضيف #
            var newInvoiceNumber = $"{nextNumber}#";

            #region map
            entity.CustomerId = dto.CustomerId;
            entity.SchoolBranchId = dto.SchoolBranchId;
            entity.TaxPercentage = dto.TaxPercentage;
            entity.GradeId = customer?.GradeId ?? null;
            entity.InstallmentId = dto.InstallmentId;
            entity.InstallmentPlanId = dto.InstallmentPlanId;
            entity.InvoiceNumber = newInvoiceNumber;
            entity.PaymentMethodId = dto.PaymentMethodId;
            entity.NetAmount = dto.NetAmount;
            entity.TotalAmount = dto.TotalAmount;
            entity.TotalDiscount = dto.TotalDiscount;
            entity.InvoiceDate = dto.InvoiceDate;
            entity.PaymentType = dto.PaymentType;
            entity.Status = InvoiceStatus.Draft;
            entity.DueDate = DueDate;
            #endregion

            #region items
            if(dto.InvoiceItemDtos != null)
            {
                foreach(var item in dto.InvoiceItemDtos)
                {
                    entity.Items.Add(new Domain.Entities.School.Invoice.InvoiceItem()
                    {
                        Amount = item.Amount,
                        NameEn = item.NameEn,
                       // Discount = item.Discount,
                        Name = item.Name,
                    });
                }
            }
            #endregion
            await _unitOfWork.Repository<Domain.Entities.School.Invoice.Invoice>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            var result = await _mediator.Send(new GetInvoiceByIdQuery(entity.Id,null));
            return ResponseResult<GetInvoiceByIdResponse>.Success(result.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
