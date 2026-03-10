namespace GradeX.Application.Features.MonthlyCalendars.Commands.Create
{
    public class CreateMonthlyCalendarValidator
        : AbstractValidator<CreateMonthlyCalendarCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateMonthlyCalendarValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            // ================= Basic Validation =================

            RuleFor(x => x.Dto.NameAr)
                .NotEmpty().WithMessage(_localizer["ARABIC_NAME_REQUIRED"])
                .MaximumLength(200);

            RuleFor(x => x.Dto.NameEn)
                .NotEmpty().WithMessage(_localizer["ENGLISH_NAME_REQUIRED"])
                .MaximumLength(200);

            RuleFor(x => x.Dto.Day)
                .NotEmpty().WithMessage(_localizer["DAY_REQUIRED"]);

            RuleFor(x => x.Dto.SchoolBranchesId)
                .NotEmpty().WithMessage(_localizer["SCHOOL_BRANCH_REQUIRED"])
                .MustAsync(SchoolBranchExists)
                .WithMessage(_localizer["SCHOOL_BRANCH_DOESN'T_EXSIT"]);

            // ================= Duration Rules =================

            RuleFor(x => x.Dto)
                .Must(ValidDuration)
                .WithMessage(_localizer["INVALID_DURATION_AND_TIME_VALUES"]);

            // ================= Target Rules =================

            RuleFor(x => x.Dto)
                .Must(HasAtLeastOneTarget)
                .WithMessage(_localizer["AtLeastOneGradeOrClassroomMustBeSelected"]);

            RuleFor(x => x.Dto)
                .MustAsync(GradesBelongToSchool)
                .WithMessage(_localizer["OneOrMoreGradesDon'tBelongToTheSelectedSchoolBranch"]);

            RuleFor(x => x.Dto)
                .MustAsync(ClassesBelongToBranch)
                .WithMessage(_localizer["OneOrMoreClassroomsDon'tBelongToTheSelectedSchoolBranch"]);
        }

        // ================= Helper Methods =================

        private bool ValidDuration(CreateMonthlyCalendarDto dto)
        {
            if (dto.Duration == MonthlyCalendarDuration.Day)
            {
                return dto.StartTime == null && dto.EndTime == null;
            }

            if (dto.StartTime == null || dto.EndTime == null)
                return false;

            return dto.StartTime < dto.EndTime;
        }

        private bool HasAtLeastOneTarget(CreateMonthlyCalendarDto dto)
        {
            var hasGrades = dto.Grades != null && dto.Grades.Any();
            var hasClasses = dto.ClassRomms != null && dto.ClassRomms.Any();

            return hasGrades || hasClasses;
        }

        private async Task<bool> SchoolBranchExists(
            Guid branchId,
            CancellationToken token)
        {
            return await _unitOfWork
                .Repository<SchoolBranches>()
                .ExistsAsync(x => x.Id == branchId);
        }

        private async Task<bool> GradesBelongToSchool(CreateMonthlyCalendarDto dto, CancellationToken token)
        {
            if (dto.Grades == null || dto.Grades.Count == 0)
                return true;

            var uniqueGradeIds = dto.Grades.Distinct().ToList();

            // 1) هات SubAcademicSystemIds الخاصة بالمدرسة من خلال الفرع
            var schoolSubSystemIds = await _unitOfWork.Repository<SchoolBranches>()
                .GetAllAsNoTracking(b => b.Id == dto.SchoolBranchesId)
                .SelectMany(b => b.School.AcademicSubSystemSchools.Select(x => x.AcademicSubSystemId))
                .Distinct()
                .ToListAsync(token);

            // لو الفرع مش موجود أو المدرسة مش مربوطة بأي SubSystem
            if (schoolSubSystemIds.Count == 0)
                return false;

            // 2) عدّ الجريدز اللي AcademicSubSystemId بتاعها ضمن الليستة
            var count = await _unitOfWork.Repository<Grade>()
      .GetAllAsNoTracking(g =>
          uniqueGradeIds.Contains(g.Id) &&
          schoolSubSystemIds.Contains(g.AcademicSubSystemId)
      )
      .CountAsync(token);


            return count == uniqueGradeIds.Count;
        }



        private async Task<bool> ClassesBelongToBranch(
            CreateMonthlyCalendarDto dto,
            CancellationToken token)
        {
            if (dto.ClassRomms == null || !dto.ClassRomms.Any())
                return true;



            var count = await _unitOfWork.Repository<Classroom>()
                .GetAllAsTracking(c =>
                    dto.ClassRomms.Contains(c.Id) &&
                    c.SchoolBrancheId == dto.SchoolBranchesId)
                .CountAsync();

            return count == dto.ClassRomms.Count;

        }
    }
}
