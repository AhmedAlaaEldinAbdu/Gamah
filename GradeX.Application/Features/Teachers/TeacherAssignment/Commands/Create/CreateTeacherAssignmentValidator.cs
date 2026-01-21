using FluentValidation;
using GradeX.Domain.Entities.Teachers;
using GradeX.Domain.Entities.Education;
using GradeX.Domain.Entities.Books;

namespace GradeX.Application.Features.TeacherAssignments.Commands.Create
{
    public class CreateTeacherAssignmentValidator : AbstractValidator<CreateTeacherAssignmentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateTeacherAssignmentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // 1️⃣ تحقق من وجود الجريد
            RuleFor(x => x.Dto.GradeId)
                .MustAsync(async (gradeId, cancellationToken) =>
                    await _unitOfWork.Repository<Grade>()
                        .GetAllAsNoTracking(g => g.Id == gradeId)
                        .AnyAsync(cancellationToken))
                .WithMessage("GRADE_NOT_FOUND");

            // 2️⃣ تحقق من وجود كل الصفوف في الجريد
            RuleForEach(x => x.Dto.ClassroomIds)
                .MustAsync(async (command, classroomId, cancellationToken) =>
                    await _unitOfWork.Repository<Classroom>()
                        .GetAllAsNoTracking(c => c.Id == classroomId && c.GradeId == command.Dto.GradeId)
                        .AnyAsync(cancellationToken))
                .WithMessage("CLASSROOM_NOT_FOUND_IN_GRADE");

            // 3️⃣ تحقق من وجود المادة في الجريد
            //RuleFor(x => x.Dto.MaterialId)
            //    .MustAsync(async (command, materialId, cancellationToken) =>
            //        await _unitOfWork.Repository<BookGrade>()
            //            .GetAllAsNoTracking(bg => bg.Id == materialId && bg.GradeId == command.Dto.GradeId)
            //            .AnyAsync(cancellationToken))
            //    .WithMessage("MATERIAL_NOT_FOUND_IN_GRADE");

            // 4️⃣ تحقق من عدم تكرار نفس المدرس لنفس الجريد والمادة
            RuleFor(x => x.Dto)
                .MustAsync(async (command, dto, cancellationToken) =>
                    !await _unitOfWork.Repository<TeacherAssignment>()
                        .GetAllAsNoTracking(t =>
                            t.TeacherId == dto.TeacherId &&
                            t.GradeId == dto.GradeId &&
                            t.MaterialId == dto.MaterialId)
                        .AnyAsync(cancellationToken))
                .WithMessage("TEACHER_ALREADY_ASSIGNED_FOR_THIS_GRADE_AND_MATERIAL");

            // 5️⃣ تحقق أن كل الكتب ضمن المادة
            RuleForEach(x => x.Dto.BookIds)
                .MustAsync(async (command, bookId, cancellationToken) =>
                    await _unitOfWork.Repository<Book>()
                        .GetAllAsNoTracking(b => b.Id == bookId && b.BookGrade.MaterialId == command.Dto.MaterialId)
                        .AnyAsync(cancellationToken))
                .WithMessage("BOOK_NOT_FOUND_IN_MATERIAL");
        }
    }
}
