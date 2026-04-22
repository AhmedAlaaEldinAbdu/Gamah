using GradeX.Application.Features.Teachers.Attendance.Dto;

namespace GradeX.Application.Features.Teachers.Attendance.Queries.GetBySchoolBranchId
{
    public class GetAttendsBySchoolBranchIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAttendsBySchoolBranchIdQuery, ResponseResult<GetAttendsBySchoolBranchIdDto>>
    {
        public async Task<ResponseResult<GetAttendsBySchoolBranchIdDto>> Handle(GetAttendsBySchoolBranchIdQuery request, CancellationToken cancellationToken)
        {
            var today = request.Request.Date ?? DateTime.Now;
            var pagination = new PaginationResultDto();
            var classRoomId = request.Request.ClassroomId ?? Guid.Empty;
            var list = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>().GetAll(x =>
                        !x.IsDeleted
                        && x.SchoolBrancheId == request.Request.SchoolBrancheId
                        && (request.Request.Status == null || x.Attendances.Where(x=> x.Date.Date == today.Date).FirstOrDefault().Status == request.Request.Status)
                       //  && (request.Request.Date == null || x.Attendances.Where(x => x.Date.Date == today.Date.Date).Any() )
                        && (request.Request.GradeId == null ||  x.TeacherAssignments.Where(x=> x.SchoolBranchesId == request.Request.SchoolBrancheId).Select(x=> x.GradeId).ToList().Contains(request.Request.GradeId ?? Guid.Empty))
                        && (request.Request.ClassroomId == null || x.TeacherAssignments.SelectMany(x => x.Classrooms).Select(x => x.ClassroomId).Contains(classRoomId))
                        && (string.IsNullOrEmpty(request.Request.Search) || x.User.FullName.Contains(request.Request.Search))
                       , request.Request.PageIndex, request.Request.PageSize, ref pagination, orderBy: x => x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault().Date, descending: false)
                            .Select(x => new TeacherAttendsBySchoolBranchIdDto()
                            {
                                Id = x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault().Id ,
                                TeacherId = x.Id,
                                CheckInTime = x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault().CheckInTime,
                                CheckOutTime = x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault().CheckOutTime,
                                Date = x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault().Date,
                                TeacherFullName = x.User.FullName ?? "",
                                Job = x.Job,
                                ClassRooms = x.TeacherAssignments.SelectMany(x => x.Classrooms).Select(x => new TecherClassRoomDto()
                                {
                                    ClassroomId = x.ClassroomId,
                                    ClassroomNameAr = x.Classroom.Name ?? "",
                                    ClassroomNameEn = x.Classroom.NameEn ?? ""
                                }).ToList(),
                               Grades = x.TeacherAssignments.Select(x => x.Grade).Select(x => new TeacherGradesDto()
                               {
                                   GradeId = x.Id,
                                   GradeNameAr = x.NameAr ?? "",
                                   GradeNameEn = x.NameEn ?? ""
                               }).ToList(),
                                Status = x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault() != null ?(int) x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault().Status : -1 ,
                                CreatedBy = new CreatedBy()
                                {
                                    CreatedById = x.CreatedById,

                                }
                            }).ToList();


            if (!list.Any())
                return ResponseResult<GetAttendsBySchoolBranchIdDto>.Success(null, _localizer["RETRIEVED_SUCCESSFULLY"]);
            var totalAttendance = list.Count(x => x.Status == (int)AttendanceStatus.Present);
            var totalAbsence = list.Count(x => x.Status == (int)AttendanceStatus.Absent);
            var totalDelay = list.Count(x => x.Status == (int)AttendanceStatus.Late);

            var total = list.Count;

            decimal attendancePercentage = total > 0
                ? Math.Round((decimal)totalAttendance / total * 100, 2)
                : 0;

            var user = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>().GetAllAsNoTracking(x => !x.IsDeleted && list.Select(c => c.CreatedBy.CreatedById.ToString()).ToList().Contains(x.UserId)).ToList();

            foreach (var item in list)
            {
                item.CreatedBy.CreatedByFullNane = user.Where(x => x.UserId == item.CreatedBy.CreatedById.ToString()).Select(x => x.User.FullName).FirstOrDefault();
                item.CreatedBy.LKAdministrativePositionId = user.Where(x => x.UserId == item.CreatedBy.CreatedById.ToString()).Select(x => x.LKAdministrativePositionId).FirstOrDefault();
                item.CreatedBy.AdministrativePositionNameAr = user.Where(x => x.UserId == item.CreatedBy.CreatedById.ToString()).Select(x => x.LKAdministrativePosition.ArabicName).FirstOrDefault() ?? "";
                item.CreatedBy.AdministrativePositionNameEn = user.Where(x => x.UserId == item.CreatedBy.CreatedById.ToString()).Select(x => x.LKAdministrativePosition.EnglishName).FirstOrDefault() ?? "";
            }

            var response = new GetAttendsBySchoolBranchIdDto
            {
                TeachersAttends = list,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize,
                TotalAttendance = totalAttendance,
                TotalAbsence = totalAbsence,
                TotalDelay = totalDelay,
                AttendancePercentage = attendancePercentage
            };

            return ResponseResult<GetAttendsBySchoolBranchIdDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
