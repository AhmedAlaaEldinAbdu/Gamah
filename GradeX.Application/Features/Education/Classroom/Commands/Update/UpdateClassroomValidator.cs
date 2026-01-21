using FluentValidation;
using GradeX.Domain.Entities.Education;
using System.IO;

namespace GradeX.Application.Features.Classrooms.Commands.Update
{
    public class UpdateClassroomValidator : AbstractValidator<UpdateClassroomCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateClassroomValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Classroom ID is required.")
                .MustAsync(async (id, cancellation) =>
                {
                    var exists = await _unitOfWork.Repository<Classroom>().ExistsAsync(id);
                    return exists;
                })
                .WithMessage("Classroom not found.");

            RuleFor(x => x.Dto)
                .NotNull().WithMessage("Classroom data is required.");

            When(x => x.Dto != null, () =>
            {
                RuleFor(x => x.Dto.Name)
                    .NotEmpty().WithMessage("Classroom name is required.")
                    .MaximumLength(200).WithMessage("Classroom name cannot exceed 200 characters.");

                RuleFor(x => x.Dto.Alias)
                    .MaximumLength(100).WithMessage("Alias cannot exceed 100 characters.");

                RuleFor(x => x.Dto.StudentNumber)
                    .GreaterThan(0).WithMessage("Student number must be greater than zero.");

                RuleFor(x => x.Dto.Note)
                    .MaximumLength(500).WithMessage("Note cannot exceed 500 characters.");

                // التحقق من وجود AcademicSystemId
                RuleFor(x => x.Dto.AcademicSystemId)
                    .NotEmpty().WithMessage("Academic system is required.")
                    .MustAsync(async (id, cancellation) =>
                    {
                        var exists = await _unitOfWork.Repository<AcademicSystem>().ExistsAsync(id);
                        return exists;
                    }).WithMessage("Academic system does not exist.");

                // التحقق من أن الـ Grade يتبع نفس AcademicSystem
                RuleFor(x => x.Dto.GradeId)
                       .NotEmpty().WithMessage("Grade is required.")
                       .MustAsync(async (id, cancellation) =>
                       {
                           var exists = await _unitOfWork.Repository<Grade>().ExistsAsync(id);
                           return exists;
                       }).WithMessage("Grade does not exist.");

                // التحقق من الصورة (اختيارية)
                RuleFor(x => x.Dto.Image)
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
