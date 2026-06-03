using GradeX.Application.Common.Response.Exceptions;
using ValidationException = GradeX.Application.Common.Response.Exceptions.ValidationException;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Delete
{
    public class StudentDeleteRequestEarlyLeaveHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<StudentDeleteRequestEarlyLeaveCommand, ResponseResult<bool>>
    {
        public async Task<ResponseResult<bool>> Handle(StudentDeleteRequestEarlyLeaveCommand request, CancellationToken cancellationToken)
        {
            var requestLeave = await _unitOfWork.Repository<Domain.Entities.Attendance.StudentRequestEarlyLeave>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .FirstOrDefaultAsync();

            if (requestLeave == null)
            {
                throw new NotFoundException(_localizer["NOT_FOUND"]);
            }

            if (requestLeave.Status != RequestStatus.Pending)
                throw new ValidationException(new List<details>
                {
                    new details { message = _localizer["ONLY_PENDING_REQUEST_CAN_BE_DELETED"]}
                });

            await _unitOfWork.Repository<Domain.Entities.Attendance.StudentRequestEarlyLeave>().DeleteAsync(requestLeave);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<bool>.Success(true, _localizer["DELETED_SUCCESSFULY"]);
        }
    }
}
