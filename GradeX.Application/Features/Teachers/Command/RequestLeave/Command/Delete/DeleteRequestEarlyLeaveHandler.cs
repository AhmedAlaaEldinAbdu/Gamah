using GradeX.Application.Common.Response.Exceptions;
using ValidationException = GradeX.Application.Common.Response.Exceptions.ValidationException;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Delete
{
    public class DeleteRequestEarlyLeaveHandler(IUnitOfWork _unitOfWork) :
        IRequestHandler<DeleteRequestEarlyLeaveCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(DeleteRequestEarlyLeaveCommand request, CancellationToken cancellationToken)
        {
            var requestLeave = await _unitOfWork.Repository<Domain.Entities.Attendance.RequestEarlyLeave>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .FirstOrDefaultAsync();

            if (requestLeave == null)
            {
                throw new NotFoundException("NotFound");
            }

            if (requestLeave.Status != RequestStatus.Pending)
                throw new ValidationException(new List<details>
                {
                    new details { message = "Only pending requests can be deleted" }
                });

            await _unitOfWork.Repository<Domain.Entities.Attendance.RequestEarlyLeave>().DeleteAsync(requestLeave);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<bool>.Success(true, "DELETED_SUCCESSFULY");
        }
    }
}
