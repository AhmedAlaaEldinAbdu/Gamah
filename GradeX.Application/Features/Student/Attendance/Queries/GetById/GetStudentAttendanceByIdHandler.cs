

using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;
using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Queries.GetById
{
    public class GetStudentAttendanceByIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetStudentAttendanceByIdQuery, ResponseResult<StudentAttendanceDto>>
    {
        public async Task<ResponseResult<StudentAttendanceDto>> Handle(GetStudentAttendanceByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.School.Attendance>()
                            .GetAllAsNoTracking(x => !x.IsDeleted && x.Id == request.AttendanceId)
                            .Select(x => new StudentAttendanceDto()
                            {
                                Id = x.Id,
                                StudentId = x.StudentId,
                                CheckInTime = x.CheckInTime,
                                CheckOutTime = x.CheckOutTime,
                                Date = x.Date,
                                EarlyLeaveReason = x.EarlyLeaveReason,
                                EarlyLeaveTime = x.EarlyLeaveTime,
                                Status = x.Status,
                            }).FirstOrDefault();


            if (entity == null)
                return ResponseResult<StudentAttendanceDto>.Error("NOT_FOUND");


            return ResponseResult<StudentAttendanceDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
        }

    }
}
