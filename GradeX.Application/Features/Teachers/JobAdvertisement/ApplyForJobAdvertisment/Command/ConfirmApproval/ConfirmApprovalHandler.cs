using GradeX.Application.Common.Response.Exceptions;
using Error = GradeX.Application.Common.Response.Error;
using ValidationException = GradeX.Application.Common.Response.Exceptions.ValidationException;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.ConfirmApproval
{
    public class ConfirmApprovalHandler(IUnitOfWork _unitOfWork, ICurrentUser _currentUser, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<ConfirmApprovalCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(ConfirmApprovalCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.Id.ToString();
            var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                    .GetAllAsNoTracking(x => x.UserId == userId)
                    .FirstOrDefault();

            if (teacher == null)
                throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);
            var applicationJob = _unitOfWork.Repository<Domain.Entities.School.ApplicationsJobAdvertisement>()
                    .GetAllAsNoTracking(j => j.Id == request.ApplicationJobId).FirstOrDefault();
            if (applicationJob == null)
                throw new NotFoundException(_localizer["APPLICATION_JOB_NOT_FOUND"]);

            if (applicationJob.ApplicationStatus != ApplicationStatus.Accept)
                throw new ValidationException(new Error(
                    message: _localizer["APPLICATION_JOB_NOT_ACCEPTED"],
                    code: "APPLICATION_JOB_NOT_ACCEPTED",
                    type: "ValidationError",
                    details: null
                ));

            teacher.SchoolBrancheId = request.SchoolBranchId;

            await _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>().UpdateAsync(teacher);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<bool>.Success(true, _localizer["CONFIRMED_SUCCESSFULLY"]);
        }
    }
}
