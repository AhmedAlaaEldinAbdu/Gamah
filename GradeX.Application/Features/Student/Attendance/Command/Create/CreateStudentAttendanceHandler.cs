using GradeX.Application.Features.Student.Attendance.Dto;
using GradeX.Application.Features.Student.Attendance.Queries.GetById;

namespace GradeX.Application.Features.Student.Attendance.Command.Create
{
    public class CreateStudentAttendanceHandler(IUnitOfWork _unitOfWork , IMediator _mediator,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateStudentAttendanceCommand, ResponseResult<StudentAttendanceDto>>
    {
        public async Task<ResponseResult<StudentAttendanceDto>> Handle(CreateStudentAttendanceCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateStudentAttendanceValidator(_unitOfWork, _localizer);
            var validation = validator.Validate(request.dto);
            if (!validation.IsValid)
            {
                var errorMessage = string.Join(", ", validation.Errors.Select(e => e.ErrorMessage));
                return ResponseResult<StudentAttendanceDto>.Error(errorMessage);
            }

            var entity = new Domain.Entities.Attendance.Attendance()
            {
                StudentId = request.dto.StudentId,
                Date = request.dto.Date,
                Status = request.dto.Status,
                CheckInTime = request.dto.Status != AttendanceStatus.Late ?   request.dto.CheckInTime : (request.dto.CheckInTime ?? TimeSpan.Zero + request.dto.DelayTime ?? TimeSpan.Zero),
                CheckOutTime = request.dto.CheckOutTime,
                EarlyLeaveReason = request.dto.EarlyLeaveReason,
                EarlyLeaveTime = request.dto.EarlyLeaveTime,
                DelayTime = request.dto.DelayTime,
                
            };

            await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().AddAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(new GetStudentAttendanceByIdQuery(entity.Id));
            return ResponseResult<StudentAttendanceDto>.Success(result.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
