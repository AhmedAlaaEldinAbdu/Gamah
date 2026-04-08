using GradeX.Application.Features.Teachers.Attendance.Dto;

namespace GradeX.Application.Features.Teachers.Attendance.Queries.GetById
{
    public class GetAttendanceByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) 
        : IRequestHandler<GetAttendanceByIdQuery, ResponseResult<AttendanceDto>>
    {
        public async Task<ResponseResult<AttendanceDto>> Handle(GetAttendanceByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>()
                            .GetAllAsNoTracking(x => !x.IsDeleted && x.Id == request.AttendanceId)
                            .Select(x => new AttendanceDto()
                            {
                                Id = x.Id,
                                TeacherId = x.TeacherId,
                                CheckInTime = x.CheckInTime,
                                CheckOutTime = x.CheckOutTime,
                                Date = x.Date,
                                EarlyLeaveReason = x.EarlyLeaveReason,
                                EarlyLeaveTime = x.EarlyLeaveTime,
                                Status = x.Status,
                            }).FirstOrDefault();


            if (entity == null)
                return ResponseResult<AttendanceDto>.Error(_localizer["NOT_FOUND"]);


            return ResponseResult<AttendanceDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }

    }
}
