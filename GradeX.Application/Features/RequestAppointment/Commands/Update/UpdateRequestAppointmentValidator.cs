using FluentValidation;
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.RequestAppointments.Commands.Update
{
    public class UpdateRequestAppointmentValidator : AbstractValidator<UpdateRequestAppointmentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateRequestAppointmentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // Appointment Id
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("RequestAppointment Id is required.")
                .MustAsync(RequestAppointmentExists).WithMessage("RequestAppointment not found.");

            // Dto required
            RuleFor(x => x.Dto)
                .NotNull().WithMessage("Dto is required.");

            When(x => x.Dto != null, () =>
            {
                // StudentId
                RuleFor(x => x.Dto.StudentId)
                    .NotEmpty().WithMessage("StudentId is required.")
                    .MustAsync(StudentExists).WithMessage("Student not found.");

                // SchoolBranchesId (optional but if provided must exist)
                RuleFor(x => x.Dto.SchoolBranchesId)
                     .NotEmpty().WithMessage("School is required.")
                    .MustAsync(SchoolBranchExistsWhenProvided)
                    .WithMessage("School branch not found.");

                // ParentId (optional but if provided must exist)
                RuleFor(x => x.Dto.ParentId)
                    .NotEmpty().WithMessage("ParentId is required.")
                    .MustAsync(ParentExistsWhenProvided)
                    .WithMessage("Parent not found.");

                // Enums: required + valid
                RuleFor(x => x.Dto.AppointmentSender)
                    .NotEqual(default(AppointmentSender)).WithMessage("AppointmentSender is required.")
                    .IsInEnum().WithMessage("Invalid AppointmentSender value.");

                RuleFor(x => x.Dto.AppointmentReciver)
                    .NotEqual(default(AppointmentReciver)).WithMessage("AppointmentReciver is required.")
                    .IsInEnum().WithMessage("Invalid AppointmentReciver value.");

                // Date must be in the future (or now)
                RuleFor(x => x.Dto.Date)
                    .NotEmpty().WithMessage("Date is required.")
                    .Must(d => d >= DateTime.UtcNow).WithMessage("Date must be in the future.");

                // Reason
                RuleFor(x => x.Dto.Reason)
                    .NotEmpty().WithMessage("Reason is required.")
                    .MaximumLength(500).WithMessage("Reason is too long (max 500 characters).");

                // Optional: prevent sender == receiver
                RuleFor(x => x.Dto)
                    .Must(dto => dto.AppointmentSender.ToString() != dto.AppointmentReciver.ToString())
                    .WithMessage("AppointmentSender and AppointmentReciver cannot be the same.");
            });
        }

        private async Task<bool> RequestAppointmentExists(Guid id, CancellationToken ct)
        {
            return await _unitOfWork.Repository<RequestAppointment>()
                .ExistsAsync(x => x.Id == id);
        }

        private async Task<bool> StudentExists(Guid studentId, CancellationToken ct)
        {
            return await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                .ExistsAsync(x => x.Id == studentId);
        }

        private async Task<bool> SchoolBranchExistsWhenProvided(Guid? branchId, CancellationToken ct)
        {
            if (!branchId.HasValue) return true;

            return await _unitOfWork.Repository<SchoolBranches>()
                .ExistsAsync(x => x.Id == branchId.Value);
        }

        private async Task<bool> ParentExistsWhenProvided(Guid? parentId, CancellationToken ct)
        {
            if (!parentId.HasValue) return true;

            // ✅ غيّر Parent حسب اسم الكيان عندك
            return await _unitOfWork.Repository<Domain.Entities.Parents.Parent>()
                .ExistsAsync(x => x.Id == parentId.Value);
        }
    }
}
