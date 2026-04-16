using GradeX.Application.Features.Teachers.Attendance.Dto;
using GradeX.Application.Features.Teachers.Attendance.Queries.GetById;
using GradeX.Application.Common.Response.Exceptions;
namespace GradeX.Application.Features.Teachers.Attendance.Command.TeacherCheckOut
{
    public class PostTeacherCheck_OutHandler(IUnitOfWork _unitOfWork, IMediator _mediator, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<PostTeacherCheck_OutCommand, TeacherResponseResult<AttendanceDto>>
    {
        public async Task<TeacherResponseResult<AttendanceDto>> Handle(PostTeacherCheck_OutCommand request, CancellationToken cancellationToken)
        {
            var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
              .GetAllAsTracking(x => x.Id == request.Request.TeacherId)
              .FirstOrDefault();

            if (teacher == null)
            {
                throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);
            }

            var date = request.Request.Date.Date;
            var nextDate = date.AddDays(1);
            var attendance = _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>()
              .GetAllAsTracking(x => x.TeacherId == request.Request.TeacherId && x.Date >= date && x.Date < nextDate)
              .FirstOrDefault();

            if (attendance != null)
            {
                attendance.CheckOutTime = request.Request.CheckOutTime;
                await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().UpdateAsync(attendance);
            }
            else
            {
                attendance = new Domain.Entities.Attendance.Attendance()
                {
                    TeacherId = request.Request.TeacherId,
                    CheckOutTime = request.Request.CheckOutTime,
                    Date = request.Request.Date,
                    Status = AttendanceStatus.Present
                };
                await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().AddAsync(attendance);

            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(new GetAttendanceByIdQuery(attendance.Id));
            return TeacherResponseResult<AttendanceDto>.Success(result.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
