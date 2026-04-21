
namespace GradeX.Application.Features.Customers.Commands.Update
{
    public class UpdateCustomerValidator : AbstractValidator<UpdateCustomerCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public UpdateCustomerValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> localizer)
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
            RuleFor(s => s.Dto)
            .Must(s =>
            {
                if (s.SchoolBranchId == null)
                    return true;
                var entity = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.SchoolBranchId).FirstOrDefault();

                return entity != null;

            }).WithMessage(_localizer["SCHOOL_NOT_FOUND"])
            .Must(s =>
            {
                if (s.StudentId == null)
                    return true;
                var entity = _unitOfWork.Repository<Domain.Entities.Students.Student>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.StudentId).FirstOrDefault();

                return entity != null;

            }).WithMessage(_localizer["STUDENT_NOT_FOUND"])
            .Must(s =>
            {
                if (s.ClassroomId == null)
                    return true;
                var entity = _unitOfWork.Repository<Domain.Entities.Education.Classroom>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.ClassroomId).FirstOrDefault();

                return entity != null;

            }).WithMessage(_localizer["CLASSROOM_NOT_FOUND"])
            .Must(s =>
            {
                if (s.GradeId == null)
                    return true;
                var entity = _unitOfWork.Repository<Domain.Entities.Education.Grade>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.GradeId).FirstOrDefault();

                return entity != null;

            }).WithMessage(_localizer["GRADE_NOT_FOUND"]);
        }



    }
}