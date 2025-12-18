using FluentValidation;
using GradeX.Application.Common.Interfaces;
using GradeX.Domain.Entities.Students;
using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.StudentApplications.Commands.Create
{
    public class CreateStudentApplicationValidator
        : AbstractValidator<CreateStudentApplicationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentApplicationValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto).NotNull();

            // ===============================
            // Required IDs
            // ===============================

            RuleFor(x => x.Dto.StudentId)
                .NotEmpty()
                .MustAsync(StudentExists)
                .WithMessage("Student not found");

            RuleFor(x => x.Dto.GradeId)
                .NotEmpty()
                .MustAsync(GradeExists)
                .WithMessage("Grade not found");

            RuleFor(x => x.Dto.TuitionFeesId)
                .NotEmpty()
                .MustAsync(TuitionFeesExists)
                .WithMessage("Tuition fees not found");

            RuleFor(x => x.Dto.SchoolBrancheId)
                .NotEmpty()
                .MustAsync(SchoolBranchExists)
                .WithMessage("School branch not found");

            RuleFor(x => x.Dto.lKPaymentMethodId)
                .NotEmpty()
                .MustAsync(PaymentMethodExists)
                .WithMessage("Payment method not found");

            // ===============================
            // Optional IDs
            // ===============================

            RuleFor(x => x.Dto.InstallmentPlanId)
                .MustAsync(InstallmentPlanExists)
                .When(x => x.Dto.InstallmentPlanId.HasValue)
                .WithMessage("Installment plan not found");

            // ===============================
            // Guardian Info
            // ===============================

            RuleFor(x => x.Dto.GuardianName)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Dto.PreviousSchoolName)
                .NotEmpty()
                .When(x => x.Dto.HasPreviousSchool)
                .WithMessage("Previous school name is required");

            // ===============================
            // Required Attachments
            // ===============================

            RuleFor(x => x.Dto.StudentPhoto)
                .NotNull()
                .WithMessage("Student photo is required")
                .Must(BeValidPdfOrImage)
                .WithMessage("Student photo must be JPG or PNG and max size 5MB");

            RuleFor(x => x.Dto.GuardianIdentity)
                .NotNull()
                .WithMessage("Guardian identity is required")
                .Must(BeValidPdfOrImage)
                .WithMessage("Guardian identity must be PDF or Image and max size 5MB");

            RuleFor(x => x.Dto.VaccinationCertificate)
                .NotNull()
                .WithMessage("Vaccination certificate is required")
                .Must(BeValidPdfOrImage)
                .WithMessage("Vaccination certificate must be PDF or Image and max size 5MB");

                 RuleFor(x => x.Dto.LastEducationCertificate)
                .Must(BeValidPdfOrImage)
                .When(x => x.Dto.LastEducationCertificate != null)
                .WithMessage("Guardian identity must be PDF or Image and max size 5MB");

                 RuleFor(x => x.Dto.EducationalCustody)
                .Must(BeValidPdfOrImage)
                .When(x => x.Dto.LastEducationCertificate != null)
                .WithMessage("Vaccination certificate must be PDF or Image and max size 5MB");


            // ===============================
            // Collections
            // ===============================

            RuleForEach(x => x.Dto.OfferIds)
                .MustAsync(OfferExists)
                .WithMessage("Offer not found");

            RuleForEach(x => x.Dto.PaidServiceIds)
                .MustAsync(PaidServiceExists)
                .WithMessage("Paid service not found");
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
