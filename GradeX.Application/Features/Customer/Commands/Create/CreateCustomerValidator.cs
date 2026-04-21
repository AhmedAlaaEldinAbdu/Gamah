

namespace GradeX.Application.Features.Customers.Commands.Create
{
    public class CreateCustomerValidator : AbstractValidator<CreateCustomerCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _localizer;


        public CreateCustomerValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> localizer)
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
            RuleFor(s => s)
            .Must(s =>
            {
                if (s.Dto.SchoolBranchId ==null)
                    return true;
               var entity = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Dto.SchoolBranchId).FirstOrDefault();

               return entity != null;

            }).WithMessage(_localizer["SCHOOL_NOT_FOUND"])
            .Must(s =>
            {
                if (s.Dto.StudentId == null)
                    return true;
                var entity = _unitOfWork.Repository<Domain.Entities.Students.Student>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Dto.StudentId).FirstOrDefault();

                return entity != null;

            }).WithMessage(_localizer["STUDENT_NOT_FOUND"])
            .Must(s =>
            {
                if (s.Dto.ClassroomId == null)
                    return true;
                var entity = _unitOfWork.Repository<Domain.Entities.Education.Classroom>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Dto.ClassroomId).FirstOrDefault();

                return entity != null;

            }).WithMessage(_localizer["CLASSROOM_NOT_FOUND"])
            .Must(s =>
            {
                if (s.Dto.GradeId == null)
                    return true;
                var entity = _unitOfWork.Repository<Domain.Entities.Education.Grade>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Dto.GradeId).FirstOrDefault();

                return entity != null;

            }).WithMessage(_localizer["GRADE_NOT_FOUND"]);
        }


    }
}
