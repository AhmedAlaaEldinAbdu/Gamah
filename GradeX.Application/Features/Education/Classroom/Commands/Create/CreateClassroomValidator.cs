using FluentValidation;
using GradeX.Domain.Entities.Education;
using System.IO;

namespace GradeX.Application.Features.Classrooms.Commands.Create
{
    public class CreateClassroomValidator : AbstractValidator<CreateClassroomCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateClassroomValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dtos)
                .NotEmpty().WithMessage("At least one classroom is required.");

            RuleForEach(x => x.Dtos).ChildRules(classroom =>
            {
                classroom.RuleFor(x => x.Name)
                    .NotEmpty().WithMessage("Classroom name is required.")
                    .MaximumLength(200).WithMessage("Classroom name cannot exceed 200 characters.");

                classroom.RuleFor(x => x.Alias)
                    .MaximumLength(100).WithMessage("Alias cannot exceed 100 characters.");

                classroom.RuleFor(x => x.StudentNumber)
                    .GreaterThan(0).WithMessage("Student number must be greater than zero.");

                classroom.RuleFor(x => x.Note)
                    .MaximumLength(500).WithMessage("Note cannot exceed 500 characters.");

                // التحقق من AcademicSystemId
                classroom.RuleFor(x => x.AcademicSystemId)
                    .NotEmpty().WithMessage("Academic system is required.")
                    .MustAsync(async (id, cancellation) =>
                    {
                        var exists = await _unitOfWork.Repository<AcademicSystem>().ExistsAsync(id);
                        return exists;
                    }).WithMessage("Academic system does not exist.");

                // التحقق من GradeId
                classroom.RuleFor(x => x.GradeId)
                    .NotEmpty().WithMessage("Grade is required.")
                    .MustAsync(async (id, cancellation) =>
                    {
                        var exists = await _unitOfWork.Repository<Grade>().ExistsAsync(id);
                        return exists;
                    }).WithMessage("Grade does not exist.");

                // الصورة اختيارية
                classroom.RuleFor(x => x.Image)
                    .Must(file =>
                    {
                        if (file == null)
                            return true;

                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                        var extension = Path.GetExtension(file.FileName)?.ToLower();
                        return extension != null && allowedExtensions.Contains(extension);
                    })
                    .WithMessage("The file must be a valid image (jpg, jpeg, png, gif).");
            });
        }
    }
}
