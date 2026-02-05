using GradeX.Application.Features.SchoolTasks.Commands.Create;
using GradeX.Domain.Entities.School;
using Microsoft.AspNetCore.Http;

public class CreateSchoolTaskValidator : AbstractValidator<CreateSchoolTaskCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateSchoolTaskValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        // ===============================
        // 1️⃣ Required Fields
        // ===============================
        //RuleFor(x => x.LKSchoolStageId)
        //    .NotEmpty().WithMessage("SCHOOL_STAGE_REQUIRED")
        //    .MustAsync(StageExists)
        //    .WithMessage("SCHOOL_STAGE_NOT_FOUND");
        RuleFor(x => x.SchoolBranchesId)
             .NotEmpty().WithMessage("SCHOOL_REQUIRED")
             .MustAsync(SchoolExists)
             .WithMessage("SCHOOL_NOT_FOUND");

        RuleFor(x => x.ClassroomId)
            .NotEmpty().WithMessage("CLASSROOM_REQUIRED")
            .MustAsync(ClassroomExists)
            .WithMessage("CLASSROOM_NOT_FOUND");

        RuleFor(x => x.MaterialId)
            .NotEmpty().WithMessage("MATERIAL_REQUIRED")
            .MustAsync(MaterialExists)
            .WithMessage("MATERIAL_NOT_FOUND");

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage("NAME_AR_REQUIRED")
            .MaximumLength(200);

        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage("NAME_EN_REQUIRED")
            .MaximumLength(200);

        // ===============================
        // 2️⃣ Dates
        // ===============================
        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("DATE_REQUIRED");

        RuleFor(x => x.DeliveryDate)
            .NotEmpty().WithMessage("DELIVERY_DATE_REQUIRED")
            .GreaterThanOrEqualTo(x => x.Date)
            .WithMessage("DELIVERY_DATE_INVALID");

        // ===============================
        // 3️⃣ Assignment Logic
        // ===============================
        RuleFor(x => x.AssignmentType)
            .IsInEnum()
            .WithMessage("INVALID_ASSIGNMENT_TYPE");

        When(x => x.AssignmentType == AssignmentType.SelectedStudents, () =>
        {
            RuleFor(x => x.StudentIds)
                .NotEmpty().WithMessage("STUDENTS_REQUIRED")
                .MustAsync(async (ids, ct) => await AllStudentsExist(ids, ct))
                .WithMessage("ONE_OR_MORE_STUDENTS_NOT_FOUND");
        });

        // ===============================
        // 4️⃣ Pages
        // ===============================
        When(x => x.StartPageNumber.HasValue || x.EndPageNumber.HasValue, () =>
        {
            RuleFor(x => x.StartPageNumber)
                .NotNull().WithMessage("START_PAGE_REQUIRED");

            RuleFor(x => x.EndPageNumber)
                .NotNull().WithMessage("END_PAGE_REQUIRED")
                .GreaterThanOrEqualTo(x => x.StartPageNumber)
                .WithMessage("END_PAGE_INVALID");
        });

        // ===============================
        // 5️⃣ Attachments
        // ===============================
        When(x => x.Attachment != null && x.Attachment.Any(), () =>
        {
            RuleForEach(x => x.Attachment)
                .Must(IsValidFile)
                .WithMessage("INVALID_FILE");
        });
    }

    // ===============================
    // DB Checks
    // ===============================
    private async Task<bool> StageExists(Guid id  ,  CancellationToken ct)
        => await _unitOfWork.LKRepository<LKSchoolStage>()
            .ExistsAsync(x => x.Id == id);

    private async Task<bool> SchoolExists(Guid id, CancellationToken ct)
    => await _unitOfWork.Repository<SchoolBranches>()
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

    // ===============================
    // File Validation
    // ===============================
    private bool IsValidFile(IFormFile file)
    {
        var allowed = new[] { ".jpg", ".png", ".pdf", ".docx" };
        var maxSize = 5 * 1024 * 1024;

        var ext = Path.GetExtension(file.FileName).ToLower();

        return allowed.Contains(ext)
               && file.Length > 0
               && file.Length <= maxSize;
    }
}
