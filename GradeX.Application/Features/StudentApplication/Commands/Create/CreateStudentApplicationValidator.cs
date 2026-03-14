namespace GradeX.Application.Features.StudentApplications.Commands.Create
{
    public class CreateStudentApplicationValidator
        : AbstractValidator<CreateStudentApplicationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentApplicationValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto).NotNull();

            // ===============================
            // Required IDs
            // ===============================

            RuleFor(x => x.Dto.StudentId)
                .NotEmpty()
                .MustAsync(StudentExists)
                .WithMessage(_localizer["StudentNotFound"]);

            RuleFor(x => x.Dto.GradeId)
                .NotEmpty()
                .MustAsync(GradeExists)
                .WithMessage(_localizer["GRADE_NOT_FOUND"]);

            RuleFor(x => x.Dto.TuitionFeesId)
                .NotEmpty()
                .MustAsync(TuitionFeesExists)
                .WithMessage(_localizer["TUITION_FEES_NOT_FOUND"]);

            RuleFor(x => x.Dto.SchoolBrancheId)
                .NotEmpty()
                .MustAsync(SchoolBranchExists)
                .WithMessage(_localizer["SCHOOL_BRANCH_NOT_FOUND"]);

            RuleFor(x => x.Dto.lKPaymentMethodId)
                .NotEmpty()
                .MustAsync(PaymentMethodExists)
                .WithMessage(_localizer["PAYMENT_METHOD_NOT_FOUND"]);

            // ===============================
            // Optional IDs
            // ===============================

            //RuleFor(x => x.Dto.InstallmentPlanId)
            //    .MustAsync(InstallmentPlanExists)
            //    .When(x => x.Dto.InstallmentPlanId.HasValue)
            //    .WithMessage("Installment plan not found");

            // ===============================
            // Guardian Info
            // ===============================


            RuleFor(x => x.Dto.PreviousSchoolName)
                .NotEmpty()
                .When(x => x.Dto.HasPreviousSchool)
                .WithMessage(_localizer["PREVIOUS_SCHOOL_NAME_REQUIRED"]);

            // ===============================
            // Required Attachments
            // ===============================




            // ===============================
            // Collections
            //// ===============================

            //RuleForEach(x => x.Dto.OfferIds)
            //    .MustAsync(OfferExists)
            //    .WithMessage("Offer not found");

            RuleForEach(x => x.Dto.PaidServiceIds)
                .MustAsync(PaidServiceExists)
                .WithMessage(_localizer["PAID_SERVICE_NOT_FOUND"]);
        }

        // ===============================
        // DB Checks
        // ===============================

        private async Task<bool> StudentExists(Guid id, CancellationToken ct)
            => await _unitOfWork.Repository<Domain.Entities.Students.Student>().ExistsAsync(id);

        private async Task<bool> GradeExists(Guid id, CancellationToken ct)
            => await _unitOfWork.Repository<Domain.Entities.Education.Grade>().ExistsAsync(id);

        private async Task<bool> TuitionFeesExists(Guid id, CancellationToken ct)
            => await _unitOfWork.Repository<Domain.Entities.School.TuitionFees>().ExistsAsync(id);

        private async Task<bool> SchoolBranchExists(Guid id, CancellationToken ct)
            => await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().ExistsAsync(id);

        private async Task<bool> PaymentMethodExists(Guid id, CancellationToken ct)
            => await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKPaymentMethod>().ExistsAsync(id);

        private async Task<bool> InstallmentPlanExists(Guid? id, CancellationToken ct)
            => id == null || await _unitOfWork.Repository<Domain.Entities.School.InstallmentPlan>().ExistsAsync(id.Value);

        private async Task<bool> OfferExists(Guid id, CancellationToken ct)
            => await _unitOfWork.Repository<Domain.Entities.School.Offer>().ExistsAsync(id);

        private async Task<bool> PaidServiceExists(Guid id, CancellationToken ct)
            => await _unitOfWork.Repository<Domain.Entities.School.TuitionFeesPaidService>().ExistsAsync(id);

        // ===============================
        // File Helpers
        // ===============================


        private bool BeValidPdfOrImage(IFormFile file)
        {
            if (file == null)
                return false;
            var allowed = new[]
            {
                "image/jpeg",
                "image/png",
                "image/jpg",
                "application/pdf"
            };

            return allowed.Contains(file.ContentType) && file.Length <= 5 * 1024 * 1024;
        }
    }
}
