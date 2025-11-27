using FluentValidation;
using GradeX.Domain.Entities.Teachers;
using GradeX.Domain.Entities.Education;
using GradeX.Domain.Entities.Books;

namespace GradeX.Application.Features.TeacherAssignments.Commands.Update
{
    public class UpdateTeacherAssignmentValidator : AbstractValidator<UpdateTeacherAssignmentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTeacherAssignmentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // 1️⃣ تحقق من وجود التعيين نفسه
            RuleFor(x => x.Id)
                .MustAsync(async (id, cancellationToken) =>
                    await _unitOfWork.Repository<TeacherAssignment>()
                        .GetAllAsNoTracking(t => t.Id == id)
                        .AnyAsync(cancellationToken))
                .WithMessage("TEACHER_ASSIGNMENT_NOT_FOUND");

            // 2️⃣ تحقق من وجود الجريد
            RuleFor(x => x.Dto.GradeId)
                .MustAsync(async (gradeId, cancellationToken) =>
                    await _unitOfWork.Repository<Grade>()
                        .GetAllAsNoTracking(g => g.Id == gradeId)
                        .AnyAsync(cancellationToken))
                .WithMessage("GRADE_NOT_FOUND");

            // 3️⃣ تحقق من وجود الصفوف ضمن الجريد
            RuleForEach(x => x.Dto.ClassroomIds)
                .MustAsync(async (command, classroomId, cancellationToken) =>
                    await _unitOfWork.Repository<Classroom>()
                        .GetAllAsNoTracking(c => c.Id == classroomId && c.GradeId == command.Dto.GradeId)
                        .AnyAsync(cancellationToken))
                .WithMessage("CLASSROOM_NOT_FOUND_IN_GRADE");

            // 4️⃣ تحقق من وجود المادة ضمن الجريد
            RuleFor(x => x.Dto.MaterialId)
                .MustAsync(async (command, materialId, cancellationToken) =>
                    await _unitOfWork.Repository<BookGrade>()
                        .GetAllAsNoTracking(bg => bg.Id == materialId && bg.GradeId == command.Dto.GradeId)
                        .AnyAsync(cancellationToken))
                .WithMessage("MATERIAL_NOT_FOUND_IN_GRADE");

            // 5️⃣ تحقق من عدم تكرار المدرس لنفس الجريد والمادة (مع استثناء التعيين الحالي)
            RuleFor(x => x.Dto)
                .MustAsync(async (command, dto, cancellationToken) =>
                    !await _unitOfWork.Repository<TeacherAssignment>()
                        .GetAllAsNoTracking(t =>
                            t.Id != command.Id && // استثناء التعيين الحالي
                            t.TeacherId == dto.TeacherId &&
                            t.GradeId == dto.GradeId &&
                            t.MaterialId == dto.MaterialId)
                        .AnyAsync(cancellationToken))
                .WithMessage("TEACHER_ALREADY_ASSIGNED_FOR_THIS_GRADE_AND_MATERIAL");

            // 6️⃣ تحقق أن كل الكتب موجودة ضمن المادة
            RuleForEach(x => x.Dto.BookIds)
                .MustAsync(async (command, bookId, cancellationToken) =>
                    await _unitOfWork.Repository<Book>()
                        .GetAllAsNoTracking(b => b.Id == bookId && b.BookGrade.MaterialId == command.Dto.MaterialId)
                        .AnyAsync(cancellationToken))
                .WithMessage("BOOK_NOT_FOUND_IN_MATERIAL");
        }
    }
}
