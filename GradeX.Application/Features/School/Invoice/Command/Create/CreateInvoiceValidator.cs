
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
        }
    }
}
