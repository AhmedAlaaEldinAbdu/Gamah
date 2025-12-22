using FluentValidation;
using GradeX.Application.Features.MonthlyCalendars.Commands.Create;
using GradeX.Domain.Entities;
using GradeX.Domain.Entities.Calendar;
using GradeX.Domain.Entities.School;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GradeX.Application.Features.MonthlyCalendars.Commands.Create
{
    public class CreateMonthlyCalendarValidator
        : AbstractValidator<CreateMonthlyCalendarCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateMonthlyCalendarValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // ================= Basic Validation =================

            RuleFor(x => x.Dto)
                .NotNull().WithMessage("Request data is required");

            RuleFor(x => x.Dto.NameAr)
                .NotEmpty().WithMessage("Arabic name is required")
                .MaximumLength(200);

            RuleFor(x => x.Dto.NameEn)
                .NotEmpty().WithMessage("English name is required")
                .MaximumLength(200);

            RuleFor(x => x.Dto.Day)
                .NotEmpty().WithMessage("Day is required");

            RuleFor(x => x.Dto.SchoolBranchesId)
                .NotEmpty().WithMessage("School branch is required")
                .MustAsync(SchoolBranchExists)
                .WithMessage("School branch does not exist");

            // ================= Duration Rules =================

            RuleFor(x => x.Dto)
                .Must(ValidDuration)
                .WithMessage("Invalid duration and time values");

            // ================= Target Rules =================

            RuleFor(x => x.Dto)
                .Must(HasAtLeastOneTarget)
                .WithMessage("At least one grade or classroom must be selected");

            RuleFor(x => x.Dto)
                .MustAsync(GradesBelongToSchool)
                .WithMessage("One or more grades do not belong to the selected school branch");

            RuleFor(x => x.Dto)
                .MustAsync(ClassesBelongToBranch)
                .WithMessage("One or more classrooms do not belong to the selected school branch");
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
            if (dto.Grades == null || !dto.Grades.Any())
                return true;

            var branch =  _unitOfWork.Repository<SchoolBranches>()
                .GetAllAsTracking(x => x.Id == dto.SchoolBranchesId).FirstOrDefault();

            if (branch == null)
                return false;

            var academicSystemId = branch.School.AcademicSystemId;
            var count = _unitOfWork.Repository<Grade>()
                .GetAllAsTracking(g =>
                    dto.Grades.Contains(g.Id) &&
                    g.AcademicSubSystem.AcademicsystemSubSystems
                        .Any(x => x.AcademicSystemId == academicSystemId)
                )
                .Count();

            return count == dto.Grades.Count;
        }


        private async Task<bool> ClassesBelongToBranch(
            CreateMonthlyCalendarDto dto,
            CancellationToken token)
        {
            if (dto.ClassRomms == null || !dto.ClassRomms.Any())
                return true;

            var branch = await _unitOfWork.Repository<SchoolBranches>()
                .GetAllAsTracking(x => x.Id == dto.SchoolBranchesId)
                .Select(x => new
                {
                    x.Id,
                    x.School.AcademicSystemId
                })
                .FirstOrDefaultAsync();

            if (branch == null)
                return false;

            var count = await _unitOfWork.Repository<Classroom>()
                .GetAllAsTracking(c =>
                    dto.ClassRomms.Contains(c.Id) &&
                    c.AcademicSystemId == branch.AcademicSystemId)
                .CountAsync();

            return count == dto.ClassRomms.Count;

        }
    }
}
