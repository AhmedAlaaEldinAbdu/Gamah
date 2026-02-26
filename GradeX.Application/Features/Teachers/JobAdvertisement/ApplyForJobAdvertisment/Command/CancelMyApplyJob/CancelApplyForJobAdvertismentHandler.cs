using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.CancelMyApplyJob
{
    public class CancelApplyForJobAdvertismentHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<CancelApplyForJobAdvertismentCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(CancelApplyForJobAdvertismentCommand request, CancellationToken cancellationToken)
        {
            var applicationJob = _unitOfWork.Repository<ApplicationsJobAdvertisement>()
                .GetAllAsNoTracking(a => a.Id == request.Id)
                .FirstOrDefault();

            if (applicationJob == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);

            applicationJob.ApplicationStatus = ApplicationStatus.Cancelled;

            await _unitOfWork.Repository<ApplicationsJobAdvertisement>().UpdateAsync(applicationJob);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<bool>.Success(true, _localizer["CANCELLED_SUCCESSFULY"]);
        }
    }
}
