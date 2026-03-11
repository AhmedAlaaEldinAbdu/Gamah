namespace GradeX.Application.Features.RequestAppointments.Commands.Update
{
    public class UpdateRequestAppointmentValidator : AbstractValidator<UpdateRequestAppointmentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateRequestAppointmentValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            // Appointment Id
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(_localizer["RequestAppointmentIdRequired"])
                .MustAsync(RequestAppointmentExists).WithMessage(_localizer["RequestAppointmentNotFound"]);


            When(x => x.Dto != null, () =>
            {
                // StudentId
                RuleFor(x => x.Dto.StudentId)
                    .NotEmpty().WithMessage(_localizer["StudentIdRequired"])
                    .MustAsync(StudentExists).WithMessage(_localizer["StudentNotFound"]);

                // SchoolBranchesId (optional but if provided must exist)
                RuleFor(x => x.Dto.SchoolBranchesId)
                     .NotEmpty().WithMessage(_localizer["SCHOOL_REQUIRED"])
                    .MustAsync(SchoolBranchExistsWhenProvided)
                    .WithMessage(_localizer["SCHOOL_BRANCH_NOT_FOUND"]);

                // ParentId (optional but if provided must exist)
                RuleFor(x => x.Dto.ParentId)
                    .NotEmpty().WithMessage(_localizer["ParentIdRequired"])
                    .MustAsync(ParentExistsWhenProvided)
                    .WithMessage(_localizer["PARENT_NOT_FOUND"]);

                // Enums: required + valid
                RuleFor(x => x.Dto.AppointmentSender)
                    .NotEqual(default(AppointmentSender)).WithMessage(_localizer["AppointmentSenderRequired"])
                    .IsInEnum().WithMessage(_localizer["InvalidAppointmenSenderValue"]);

                RuleFor(x => x.Dto.AppointmentReciver)
                    .NotEqual(default(AppointmentReciver)).WithMessage("AppointmentReciver is required.")
                    .IsInEnum().WithMessage(_localizer["InvalidAppointmentReciverValue"]);

                // Date must be in the future (or now)
                RuleFor(x => x.Dto.Date)
                    .NotEmpty().WithMessage(_localizer["DateRequired"])
                    .Must(d => d >= DateTime.UtcNow).WithMessage(_localizer["DateMustBeInTheFuture"]);

                // Reason
                RuleFor(x => x.Dto.Reason)
                    .NotEmpty().WithMessage(_localizer["ReasonRequired"])
                    .MaximumLength(500).WithMessage(_localizer["ReasonIsTooLong(Max500Characters)"]);

                // Optional: prevent sender == receiver
                RuleFor(x => x.Dto)
                    .Must(dto => dto.AppointmentSender.ToString() != dto.AppointmentReciver.ToString())
                    .WithMessage(_localizer["AppointmentSenderAndAppointmentReciverCannotBeTheSame"]);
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
