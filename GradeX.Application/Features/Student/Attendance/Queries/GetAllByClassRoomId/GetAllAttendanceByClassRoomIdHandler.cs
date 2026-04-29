

using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Queries.GetAllByClassRoomId
{
    public class GetAllAttendanceByClassRoomIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllAttendanceByClassRoomIdQuery, TeacherResponseResult<GetAllAttendanceByClassRoomIdResponse>>
    {
        public async Task<TeacherResponseResult<GetAllAttendanceByClassRoomIdResponse>> Handle(GetAllAttendanceByClassRoomIdQuery request, CancellationToken cancellationToken)
        {
            var today = request.dto.Date ?? DateTime.Now;
            var pagination = new PaginationResultDto();
            var classRoomId = request.ClassRoomId;

            var list = _unitOfWork.Repository<Domain.Entities.Students.Student>()
    .GetAll(x =>
        x.SchoolBrancheId == request.SchoolBrancheId &&
        x.ClassroomId == classRoomId &&
        (string.IsNullOrEmpty(request.dto.Search) ||
         x.FirstName.Contains(request.dto.Search) ||
         x.SecondName.Contains(request.dto.Search) ||
         x.ThirdName.Contains(request.dto.Search) ||
         x.FourthName.Contains(request.dto.Search)),
        request.dto.PageIndex,
        request.dto.PageSize,
        ref pagination,
        orderBy: x => x.Attendances
            .Where(a => a.Date.Date == today.Date)
            .Select(a => a.Date)
            .FirstOrDefault(),
        descending: false)

    .Select(x => new GetAllAttendanceByClassRoomIdDto()
    {
        StudentId = x.Id,

        CheckInTime = x.Attendances
            .Where(a => a.Date.Date == today.Date)
            .Select(a => (TimeSpan?)a.CheckInTime)
            .FirstOrDefault(),

        CheckOutTime = x.Attendances
            .Where(a => a.Date.Date == today.Date)
            .Select(a => (TimeSpan?)a.CheckOutTime)
            .FirstOrDefault(),

        Date = x.Attendances
            .Where(a => a.Date.Date == today.Date)
            .Select(a => (DateTime?)a.Date)
            .FirstOrDefault(),

        StudentName = x.FirstName + " " + x.SecondName + " " + x.ThirdName + " " + x.FourthName,

        ProfilePicture = x.ProfilePicture,

        AttendanceId = x.Attendances
            .Where(a => a.Date.Date == today.Date)
            .Select(a =>(Guid?) a.Id)
            .FirstOrDefault(),
        EarlyLeaveReason = x.Attendances
            .Where(a => a.Date.Date == today.Date)
            .Select(a => a.EarlyLeaveReason)
            .FirstOrDefault(),
        EarlyLeaveTime = x.Attendances
            .Where(a => a.Date.Date == today.Date)
            .Select(a => a.EarlyLeaveTime)
            .FirstOrDefault(),

        DelayTime = x.Attendances
            .Where(a => a.Date.Date == today.Date)
            .Select(a => a.DelayTime)
            .FirstOrDefault(),

        Status = x.Attendances
            .Where(a => a.Date.Date == today.Date)
            .Select(a => a.Status)
            .FirstOrDefault()
    })
    .ToList();

            var totalAttendance = list.Count(x => x.Status == AttendanceStatus.Present);
            var totalAbsence = list.Count(x => x.Status ==  AttendanceStatus.Absent);
            var totalDelay = list.Count(x => x.Status == AttendanceStatus.Late);
            var totalStudents = list.Count();

            var response = new GetAllAttendanceByClassRoomIdResponse
            {
                Attendances = list,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize,
                TotalAttendance = totalAttendance,
                TotalAbsence = totalAbsence,
                TotalDelay = totalDelay,
                TotalStudents = totalStudents
            };

            return TeacherResponseResult<GetAllAttendanceByClassRoomIdResponse>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
