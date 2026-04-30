

using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Student.Attendance.Dto;
using GradeX.Application.Features.Student.Attendance.Queries.GetById;

namespace GradeX.Application.Features.Student.Attendance.Command.EditMobile
{
    public class EditStudentAttendanceMobileHandler(IUnitOfWork _unitOfWork, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<EditStudentAttendanceMobileCommand, TeacherResponseResult<StudentAttendanceDto>>
    {
        public async Task<TeacherResponseResult<StudentAttendanceDto>> Handle(EditStudentAttendanceMobileCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().GetAllAsNoTracking(x => x.IsDeleted == false && x.Id == request.Id).FirstOrDefaultAsync();

            if (entity == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);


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
            return TeacherResponseResult<StudentAttendanceDto>.Success(result.Data, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}
