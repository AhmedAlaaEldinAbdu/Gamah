
using FluentValidation;

namespace GradeX.Application.Features.School.Invoice.Command.Create
{
    public class CreateInvoiceValidator : AbstractValidator<CreateInvoiceCommand>
    {
        private readonly IUnitOfWork _unitOfWork; 
        private readonly IStringLocalizer<SharedResource> _localizer;

        public CreateInvoiceValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> localizer)
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;

            RuleFor(s => s)
           .Must(s =>
           {
               var entity = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.SchoolBranchId).FirstOrDefault();

               return entity != null;

           }).WithMessage(_localizer["SCHOOL_NOT_FOUND"])
           .Must(s =>
           {
               var entity = _unitOfWork.Repository<Domain.Entities.Customers.Customer>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.CustomerId).FirstOrDefault();

               return entity != null;

           }).WithMessage(_localizer["CUSTOMER_NOT_FOUND"])
      .Must(s =>
      {
          if (s.Request.InstallmentId == null)
              return true;
          var entity = _unitOfWork.Repository<Domain.Entities.School.Installment>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.InstallmentId).FirstOrDefault();

          return entity != null;

      }).WithMessage(_localizer["INSTALLMENT_NOT_FOUND"])
          .Must(s =>
          {
              if (s.Request.InstallmentPlanId == null)
              {
                  return true;
              }
              var entity = _unitOfWork.Repository<Domain.Entities.School.InstallmentPlan>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.InstallmentPlanId).FirstOrDefault();

              return entity != null;

          }).WithMessage(_localizer["INSTALLMENT_PLAN_NOT_FOUND"])
          .Must(s =>
          {
              var entity = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKPaymentMethod>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.PaymentMethodId).FirstOrDefault();

              return entity != null;

          }).WithMessage(_localizer["PAYMENT_METHOD_NOT_FOUND"]);

            RuleFor(x => x.Request.TotalAmount)
            .Must((request, totalAmount) =>
            {
                var sum = request.Request.InvoiceItemDtos.Sum(i => i.Amount);
                return totalAmount == sum;
            })
            .WithMessage(_localizer["TheTotalAmountMustEqualTheSumOfTheItems"]);
            RuleFor(x => x)
           .Must(request =>
           {
               var total = request.Request.InvoiceItemDtos.Sum(i => i.Amount);
               var discount = request.Request.TotalDiscount ?? 0;

               var afterDiscount = total - discount;

               var tax = request.Request.TaxPercentage.HasValue
                   ? afterDiscount * (request.Request.TaxPercentage.Value / 100)
                   : 0;

               var expectedNet = afterDiscount + tax;

               return request.Request.NetAmount == expectedNet;
           })
           .WithMessage(_localizer["TheNetInvoiceIsIncorrect"]);
            RuleFor(x => x.Request.InvoiceItemDtos)
           .NotEmpty().WithMessage(_localizer["InvoiceMustContainatLeastOneItem"]);

            // 🔹 منع التكرار (Arabic Name)
            RuleFor(x => x.Request.InvoiceItemDtos)
                .Must(items =>
                    items.Select(i => i.Name.Trim().ToLower())
                         .Distinct()
                         .Count() == items.Count)
                .WithMessage(_localizer["DuplicateArabicitemnamesarenotallowed"]);

            // 🔹 منع التكرار (English Name)
            RuleFor(x => x.Request.InvoiceItemDtos)
                .Must(items =>
                    items.Where(i => !string.IsNullOrWhiteSpace(i.NameEn))
                         .Select(i => i.NameEn.Trim().ToLower())
                         .Distinct()
                         .Count()
                    ==
                    items.Count(i => !string.IsNullOrWhiteSpace(i.NameEn)))
                .WithMessage(_localizer["DuplicateEnglishitemnamesarenotallowed"]);

            // 🔹 Validation لكل Item
            RuleForEach(x => x.Request.InvoiceItemDtos).ChildRules(item =>
            {
                // Arabic Name
                item.RuleFor(i => i.Name)
                    .NotEmpty().WithMessage("Arabic name is required.")
                    .Matches(@"^[\u0600-\u06FF0-9\s]+$")
                    .WithMessage(_localizer["ArabicnamemustcontainonlyArabiclettersandnumbers"]);

                // English Name
                item.RuleFor(i => i.NameEn)
                    .Matches(@"^[A-Za-z0-9\s]+$")
                    .When(i => !string.IsNullOrWhiteSpace(i.NameEn))
                    .WithMessage(_localizer["EnglishnamemustcontainonlyEnglishlettersandnumbers"]);
            });
        }
    }
}
