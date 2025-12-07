
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;
using GradeX.Application.Features.Teachers.Attendance.Dto;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GradeX.Application.Features.Teachers.Attendance.Queries.GetAll
{
    public class GetAllAttendanceHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllAttendanceQuery, ResponseResult<GetAllAttendanceDto>>
    {
        public async Task<ResponseResult<GetAllAttendanceDto>> Handle(GetAllAttendanceQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            
           var list = _unitOfWork.Repository<Domain.Entities.School.Attendance>().GetAll(x=> 
                       !x.IsDeleted 
                       && x.TeacherId == request.Request.TeacherId 
                       && (request.Request.Status == null || x.Status == request.Request.Status)
                       && (request.Request.Date == null || x.Date.Date == request.Request.Date.Value.Date)
                      , request.Request.PageIndex , request.Request.PageSize, ref pagination, orderBy: x => x.Date,  descending: false)
                           .Select(x=> new AttendanceDto()
                            {
                                Id = x.Id,
                                TeacherId = x.TeacherId,
                                CheckInTime = x.CheckInTime,
                                CheckOutTime = x.CheckOutTime,
                                Date = x.Date,
                                EarlyLeaveReason = x.EarlyLeaveReason,
                                EarlyLeaveTime = x.EarlyLeaveTime,
                                Status = x.Status,
                            }).ToList();

            if (!list.Any())
                return ResponseResult<GetAllAttendanceDto>.Error("NOT_FOUND");

            var totalAttendance = list.Count(x => x.Status == AttendanceStatus.Present );
            var totalAbsence = list.Count(x => x.Status == AttendanceStatus.Absent);
            var totallLate = list.Count(x => x.Status == AttendanceStatus.Late);

            var response = new GetAllAttendanceDto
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

            return ResponseResult<GetAllAttendanceDto>.Success(response, "RETRIEVED_SUCCESSFULLY");

        }
    }
}
