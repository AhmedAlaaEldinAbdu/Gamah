
using GradeX.Application.Features.Student.Attendance.Dto;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GradeX.Application.Features.Student.Attendance.Queries.GetAll
{
    public class GetAllStudentAttendanceHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllStudentAttendanceQuery, ResponseResult<GetAllStudentAttendanceDto>>
    {
        public async Task<ResponseResult<GetAllStudentAttendanceDto>> Handle(GetAllStudentAttendanceQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            
           var list = _unitOfWork.Repository<Domain.Entities.School.Attendance>().GetAll(x=> 
                       !x.IsDeleted 
                       && x.StudentId == request.Request.StudentId 
                       && (request.Request.Status == null || x.Status == request.Request.Status)
                       && (request.Request.Date == null || x.Date.Date == request.Request.Date.Value.Date)
                      , request.Request.PageIndex , request.Request.PageSize, ref pagination, orderBy: x => x.Date,  descending: false)
                           .Select(x=> new StudentAttendanceDto()
                            {
                                Id = x.Id,
                                StudentId = x.StudentId,
                                CheckInTime = x.CheckInTime,
                                CheckOutTime = x.CheckOutTime,
                                Date = x.Date,
                                EarlyLeaveReason = x.EarlyLeaveReason,
                                EarlyLeaveTime = x.EarlyLeaveTime,
                                Status = x.Status,
                            }).ToList();

            if (!list.Any())
                return ResponseResult<GetAllStudentAttendanceDto>.Error("NOT_FOUND");

            var totalAttendance = list.Count(x => x.Status == AttendanceStatus.Present );
            var totalAbsence = list.Count(x => x.Status == AttendanceStatus.Absent);
            var totallLate = list.Count(x => x.Status == AttendanceStatus.Late);

            var response = new GetAllStudentAttendanceDto
            {
                Attendances = list,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize ,
                TotalAbsence= totalAbsence,
                TotalAttendance= totalAttendance,
                TotalLate = totallLate

            };

            return ResponseResult<GetAllStudentAttendanceDto>.Success(response, "RETRIEVED_SUCCESSFULLY");

        }
    }
}
