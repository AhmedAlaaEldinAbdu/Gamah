using FluentValidation;
using GradeX.Application.Features.Students.Commands.Update;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.Students.Commands.Update
{
    public class UpdateStudentValidator : AbstractValidator<UpdateStudentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateStudentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // التأكد من أن الـ Id موجود في قاعدة البيانات
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Student Id is required.")
                .MustAsync(async (id, cancellation) =>
                {
                    return await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                        .GetAllNoTracking()
                        .AnyAsync(s => s.Id == id, cancellationToken: cancellation);
                }).WithMessage("Student not found.");

            // Validation للـ DTO (شبه الـ Create)
            When(x => x.Dto != null, () =>
            {
                RuleFor(x => x.Dto.FirstName)
                    .NotEmpty().WithMessage("First name is required.")
                    .MaximumLength(50);

                RuleFor(x => x.Dto.SecondName)
                    .NotEmpty().WithMessage("Second name is required.")
                    .MaximumLength(50);

                RuleFor(x => x.Dto.ThirdName)
                    .NotEmpty().WithMessage("Third name is required.")
                    .MaximumLength(50);

                RuleFor(x => x.Dto.FourthName)
                    .NotEmpty().WithMessage("Fourth name is required.")
                    .MaximumLength(50);

                RuleFor(x => x.Dto.LKCountryId)
                    .NotEmpty().WithMessage("Country is required.")
                    .MustAsync(async (countryId, cancellation) =>
                    {
                        return await _unitOfWork.LKRepository<LKCountries>()
                            .GetAllNoTracking()
                            .AnyAsync(c => c.Id == countryId, cancellationToken: cancellation);
                    }).WithMessage("Country not found.");

                RuleFor(x => x.Dto.SchoolBrancheId)
                    .MustAsync(async (schoolId, cancellation) =>
                    {
                        if (schoolId == null) return true;
                        return await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                            .GetAllNoTracking()
                            .AnyAsync(s => s.Id == schoolId, cancellationToken: cancellation);
                    }).WithMessage("School branch not found.");

                RuleFor(x => x.Dto.GradeId)
                    .MustAsync(async (gradeId, cancellation) =>
                    {
                        if (gradeId == null) return true;
                        return await _unitOfWork.Repository<Grade>()
                            .GetAllNoTracking()
                            .AnyAsync(g => g.Id == gradeId, cancellationToken: cancellation);
                    }).WithMessage("Grade not found.");
                RuleFor(x => x.Dto.ClassroomId)
        .MustAsync(async (ClassroomId, cancellation) =>
        {
            if (ClassroomId == null) return true; // لو مش محدد، يبقى اختياري
            return await _unitOfWork.Repository<Classroom>()
                .GetAllNoTracking()
                .AnyAsync(g => g.Id == ClassroomId, cancellationToken: cancellation);
        }).WithMessage("Classroom not found.");

                RuleFor(x => x.Dto.DateOfBirth)
                    .NotEmpty().WithMessage("Date of birth is required.")
                    .LessThan(DateTime.Now).WithMessage("Date of birth must be in the past.");

                RuleFor(x => x.Dto.HasDisability)
                    .NotNull().WithMessage("HasDisability is required.");

                RuleFor(x => x.Dto.DisabilityType)
                    .NotEmpty().When(x => x.Dto.HasDisability)
                    .WithMessage("Disability type is required if HasDisability is true.");

                RuleFor(x => x.Dto.ParentId)
                    .NotEmpty().WithMessage("Parent is required.")
                    .MustAsync(async (parentId, cancellation) =>
                    {
                        return await _unitOfWork.Repository<Domain.Entities.Parents.Parent>()
                            .GetAllNoTracking()
                            .AnyAsync(p => p.Id == parentId, cancellationToken: cancellation);
                    }).WithMessage("Parent not found.");

                // Validation للـ ProfilePicture لو موجودة
                RuleFor(x => x.Dto.ProfilePicture)
                    .Must(file => file == null || file.Length <= 2 * 1024 * 1024)
                    .WithMessage("Profile picture must be less than 2MB.");
            });
        }
    }
}
