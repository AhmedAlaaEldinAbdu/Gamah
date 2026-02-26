using GradeX.Application.Features.Teachers.Attendance.Dto;
using GradeX.Application.Features.Teachers.Attendance.Queries.GetById;

namespace GradeX.Application.Features.Teachers.Attendance.Command.Edit
{
    public class EditAttendanceHandler(IUnitOfWork _unitOfWork, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<EditAttendanceCommand, ResponseResult<AttendanceDto>>
    {
        public async Task<ResponseResult<AttendanceDto>> Handle(EditAttendanceCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().GetAllAsNoTracking(x => x.IsDeleted == false && x.Id == request.Id).FirstOrDefaultAsync();

            if (entity == null)
                return ResponseResult<AttendanceDto>.Error(_localizer["NOT_FOUND"]);


            entity.TeacherId = request.dto.TeacherId;
            entity.Date = request.dto.Date;
            entity.Status = request.dto.Status;
            entity.CheckInTime = request.dto.CheckInTime;
            entity.CheckOutTime = request.dto.CheckOutTime;
            entity.EarlyLeaveReason = request.dto.EarlyLeaveReason;
            entity.EarlyLeaveTime = request.dto.EarlyLeaveTime;


            await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().UpdateAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(new GetAttendanceByIdQuery(entity.Id));
            return ResponseResult<AttendanceDto>.Success(result.Data, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}
