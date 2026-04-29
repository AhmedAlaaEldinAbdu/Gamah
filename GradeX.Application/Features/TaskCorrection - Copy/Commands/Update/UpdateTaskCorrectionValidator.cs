
namespace GradeX.Application.Features.TaskCorrections.Commands.Update
{
    public class UpdateTaskCorrectionTeacherValidator : AbstractValidator<UpdateTaskCorrectionTeacherCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTaskCorrectionTeacherValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            // TaskStudentId required
            RuleFor(x => x.TaskStudentId)
                .NotEmpty()
                .WithMessage("TASK_STUDENT_ID_REQUIRED")
                  .MustAsync(TaskStudentExists)
                .WithMessage("TASK_STUDENT_NOT_FOUND");

            // CorrectionType required
            RuleFor(x => x.CorrectionType)
                .IsInEnum()
                .WithMessage("INVALID_CORRECTION_TYPE");

            // ===== Score Based Correction =====
            When(x => x.CorrectionType == CorrectionType.Score, () =>
            {
                RuleFor(x => x.StudentScore)
                    .NotNull()
                    .WithMessage("STUDENT_SCORE_REQUIRED");

                RuleFor(x => x.MaxScore)
                    .NotNull()
                    .WithMessage("MAX_SCORE_REQUIRED");

                RuleFor(x => x)
                    .Must(x => x.StudentScore <= x.MaxScore)
                    .WithMessage("STUDENT_SCORE_CANNOT_EXCEED_MAX_SCORE");
            });

            // ===== Evaluation Based Correction =====
            When(x => x.CorrectionType == CorrectionType.Evaluation, () =>
            {
                RuleFor(x => x.EvaluationGrade)
                    .NotNull()
                    .WithMessage("EVALUATION_GRADE_REQUIRED");
            });
        }
        private async Task<bool> TaskStudentExists(Guid taskStudentId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Repository<TaskStudent>()
                .ExistsAsync(x => x.Id == taskStudentId);
        }






    }



    
}