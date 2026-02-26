using GradeX.Application.Features.Teachers.Attendance.Dto;
using GradeX.Application.Features.Teachers.Attendance.Queries.GetById;

namespace GradeX.Application.Features.Teachers.Attendance.Command.Create
{
    public class CreateAttendanceHandler(IUnitOfWork _unitOfWork , IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateAttendanceCommand, ResponseResult<AttendanceDto>>
    {
        public async Task<ResponseResult<AttendanceDto>> Handle(CreateAttendanceCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateAttendanceValidator(_unitOfWork);
            var validation = validator.Validate(request.dto);
            if (!validation.IsValid)
            {
                var errorMessage = string.Join(", ", validation.Errors.Select(e => e.ErrorMessage));
                return ResponseResult<AttendanceDto>.Error(errorMessage);
            }

            var entity = new Domain.Entities.Attendance.Attendance()
            {
                TeacherId = request.dto.TeacherId,
                Date = request.dto.Date,
                Status = request.dto.Status,
                CheckInTime = request.dto.Status != AttendanceStatus.Late ?   request.dto.CheckInTime : (request.dto.CheckInTime ?? TimeSpan.Zero + request.dto.DelayTime ?? TimeSpan.Zero),
                CheckOutTime = request.dto.CheckOutTime,
                EarlyLeaveReason = request.dto.EarlyLeaveReason,
                EarlyLeaveTime = request.dto.EarlyLeaveTime,
                DelayTime = request.dto.DelayTime
            };

            await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().AddAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(new GetAttendanceByIdQuery(entity.Id));
            return ResponseResult<AttendanceDto>.Success(result.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
