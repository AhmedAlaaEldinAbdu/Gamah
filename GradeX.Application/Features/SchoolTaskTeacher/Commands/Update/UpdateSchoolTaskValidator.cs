using GradeX.Application.Features.SchoolTasks.Commands.Update;

public class UpdateSchoolTaskTeacherValidator : AbstractValidator<UpdateSchoolTaskTeacherCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSchoolTaskTeacherValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
    {
        _unitOfWork = unitOfWork;

        // ===============================
        // 0️⃣ Task Id
        // ===============================
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(_localizer["TASK_ID_REQUIRED"])
            .MustAsync(TaskExists)
            .WithMessage(_localizer["TASK_NOT_FOUND"]);


        // ===============================
        // 1️⃣ Required Fields
        // ===============================
        //RuleFor(x => x.LKSchoolStageId)
        //    .NotEmpty().WithMessage("SCHOOL_STAGE_REQUIRED")
        //    .MustAsync(StageExists)
        //    .WithMessage("SCHOOL_STAGE_NOT_FOUND");

        RuleFor(x => x.SchoolBranchesId)
            .NotEmpty().WithMessage(_localizer["SCHOOL_REQUIRED"])
            .MustAsync(SchoolExists)
            .WithMessage(_localizer["SCHOOL_NOT_FOUND"]);

        RuleFor(x => x.ClassroomId)
            .NotEmpty().WithMessage(_localizer["CLASSROOM_REQUIRED"])
            .MustAsync(ClassroomExists)
            .WithMessage(_localizer["CLASSROOM_NOT_FOUND"]);

        RuleFor(x => x.MaterialId)
            .NotEmpty().WithMessage(_localizer["MATERIAL_REQUIRED"])
            .MustAsync(MaterialExists)
            .WithMessage(_localizer["MATERIAL_NOT_FOUND"]);

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
            .MaximumLength(200);

        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
            .MaximumLength(200);

        // ===============================
        // 2️⃣ Dates
        // ===============================
        RuleFor(x => x.Date)
            .NotEmpty().WithMessage(_localizer["DATE_REQUIRED"]);

        RuleFor(x => x.DeliveryDate)
            .NotEmpty().WithMessage(_localizer["DELIVERY_DATE_REQUIRED"])
            .GreaterThanOrEqualTo(x => x.Date)
            .WithMessage(_localizer["DELIVERY_DATE_INVALID"]);

        // ===============================
        // 3️⃣ Assignment Logic
        // ===============================
        RuleFor(x => x.AssignmentType)
            .IsInEnum()
            .WithMessage(_localizer["INVALID_ASSIGNMENT_TYPE"]);

        When(x => x.AssignmentType == AssignmentType.SelectedStudents, () =>
        {
            RuleFor(x => x.StudentIds)
                .NotEmpty().WithMessage(_localizer["STUDENTS_REQUIRED"])
                .MustAsync(AllStudentsExist)
                .WithMessage(_localizer["StudentNotFound"]);
        });

        // ===============================
        // 4️⃣ Pages
        // ===============================
        When(x => x.StartPageNumber.HasValue || x.EndPageNumber.HasValue, () =>
        {
            RuleFor(x => x.StartPageNumber)
                .NotNull().WithMessage(_localizer["START_PAGE_REQUIRED"]);

            RuleFor(x => x.EndPageNumber)
                .NotNull().WithMessage(_localizer["END_PAGE_REQUIRED"])
                .GreaterThanOrEqualTo(x => x.StartPageNumber)
                .WithMessage(_localizer["END_PAGE_INVALID"]);
        });

        // ===============================
        // Attachments Existence Rule
        // ===============================
        RuleFor(x => x)
            .Must(x =>
                (x.AttachmentUrls != null && x.AttachmentUrls.Any()) ||
                (x.Attachment != null && x.Attachment.Any())
            )
            .WithMessage(_localizer["ATTACHMENT_REQUIRED"]);

    }

    // ===============================
    // DB Checks
    // ===============================
    private async Task<bool> TaskExists(Guid id, CancellationToken ct)
        => await _unitOfWork.Repository<SchoolTask>()
            .ExistsAsync(x => x.Id == id);
    private async Task<bool> SchoolExists(Guid id, CancellationToken ct)
        => await _unitOfWork.Repository<SchoolBranches>()
            .ExistsAsync(x => x.Id == id);

    private async Task<bool> StageExists(Guid id, CancellationToken ct)
        => await _unitOfWork.LKRepository<LKSchoolStage>()
            .ExistsAsync(x => x.Id == id);

    private async Task<bool> ClassroomExists(Guid id, CancellationToken ct)
        => await _unitOfWork.Repository<Classroom>()
            .ExistsAsync(x => x.Id == id);

    private async Task<bool> MaterialExists(Guid id, CancellationToken ct)
        => await _unitOfWork.Repository<Material>()
            .ExistsAsync(x => x.Id == id);

    private async Task<bool> AllStudentsExist(
        List<Guid> ids,
        CancellationToken ct)
    {
        var count = await _unitOfWork.Repository<Student>()
            .CountAsync(x => ids.Contains(x.Id), ct);

        return count == ids.Count;
    }
}
