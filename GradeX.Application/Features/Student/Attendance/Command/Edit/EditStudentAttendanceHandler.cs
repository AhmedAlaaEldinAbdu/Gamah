using GradeX.Application.Features.Student.Attendance.Dto;
using GradeX.Application.Features.Student.Attendance.Queries.GetById;

namespace GradeX.Application.Features.Student.Attendance.Command.Edit
{
    public class EditStudentAttendanceHandler(IUnitOfWork _unitOfWork, IMediator _mediator , IStringLocalizer<SharedResource> _localizer) 
        : IRequestHandler<EditStudentAttendanceCommand, ResponseResult<StudentAttendanceDto>>
    {
        public async Task<ResponseResult<StudentAttendanceDto>> Handle(EditStudentAttendanceCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().GetAllAsNoTracking(x => x.IsDeleted == false && x.Id == request.Id).FirstOrDefaultAsync();

            if (entity == null)
                return ResponseResult<StudentAttendanceDto>.Error(_localizer["NOT_FOUND"]);


            entity.StudentId = request.dto.StudentId;
            entity.Date = request.dto.Date;
            entity.Status = request.dto.Status;
            entity.CheckInTime = request.dto.CheckInTime;
            entity.CheckOutTime = request.dto.CheckOutTime;
            entity.EarlyLeaveReason = request.dto.EarlyLeaveReason;
            entity.EarlyLeaveTime = request.dto.EarlyLeaveTime;


            await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().UpdateAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(new GetStudentAttendanceByIdQuery(entity.Id));
            return ResponseResult<StudentAttendanceDto>.Success(result.Data, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}
