using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.Delete
{
    public class DeleteApplyForJobAdvertismentHandler(IUnitOfWork _unitOfWork) :
        IRequestHandler<DeleteApplyForJobAdvertismentCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(DeleteApplyForJobAdvertismentCommand request, CancellationToken cancellationToken)
        {
            var applicationJob = _unitOfWork.Repository<Domain.Entities.Teachers.TeacherApplicationJob>()
                .GetAllAsNoTracking(a => a.Id == request.Id)
                .FirstOrDefault();

            if (applicationJob == null)
                throw new NotFoundException("NotFound");

            await _unitOfWork.Repository<Domain.Entities.Teachers.TeacherApplicationJob>().DeleteAsync(applicationJob);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<bool>.Success(true, "DELETED_SUCCESSFULY");
        }
    }
}
