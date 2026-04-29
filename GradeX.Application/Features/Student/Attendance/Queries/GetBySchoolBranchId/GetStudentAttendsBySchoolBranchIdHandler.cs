

using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Queries.GetBySchoolBranchId
{
    public class GetStudentAttendsBySchoolBranchIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetStudentAttendsBySchoolBranchIdQuery, ResponseResult<GetStudentAttendanceBySchoolBranchIdDto>>
    {
        public async Task<ResponseResult<GetStudentAttendanceBySchoolBranchIdDto>> Handle(GetStudentAttendsBySchoolBranchIdQuery request, CancellationToken cancellationToken)
        {
            var today = request.Request.Date ?? DateTime.Now;
            var pagination = new PaginationResultDto();
            var classRoomId = request.Request.ClassroomId ?? Guid.Empty;
            var list = _unitOfWork.Repository<Domain.Entities.Students.Student>().GetAll(x =>
                        !x.IsDeleted
                        && x.SchoolBrancheId == request.Request.SchoolBrancheId
                        && (request.Request.Status == null || x.Attendances.Where(x=> x.Date.Date == today.Date).FirstOrDefault().Status == request.Request.Status)
                      //   && (request.Request.Date == null || x.Attendances.Where(x => x.Date.Date == today.Date.Date).Any())
                        && (request.Request.LKSchoolStageId == null || x.Grade.LKSchoolStageId == request.Request.LKSchoolStageId)
                        && (request.Request.ClassroomId == null || x.ClassroomId == request.Request.ClassroomId)
                        && (string.IsNullOrEmpty(request.Request.Search) || 
                        x.FirstName.Contains(request.Request.Search) ||
                        x.SecondName.Contains(request.Request.Search) ||
                        x.ThirdName.Contains(request.Request.Search) ||
                        x.FourthName.Contains(request.Request.Search))
                       , request.Request.PageIndex, request.Request.PageSize, ref pagination, orderBy: x => x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault().Date, descending: false)
                            .Select(x => new StudentAttendsBySchoolBranchIdDto()
                            {
                                Id = x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault().Id ,
                                StudentId = x.Id,
                                CheckInTime = x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault().CheckInTime,
                                CheckOutTime = x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault().CheckOutTime,
                                Date = x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault().Date,
                                TeacherFullName = $"{x.FirstName + " " + x.SecondName +" " + x.ThirdName + " " + x.FourthName}"?? "",
                                 ClassroomId = x.ClassroomId,
                                 ClassroomNameAr = x.Classroom.Name,
                                 ClassroomNameEn = x.Classroom.NameEn,
                                LKSchoolStageId = x.Grade != null ?  x.Grade.LKSchoolStageId : Guid.Empty,
                                LKSchoolStageNameAr = x.Grade != null ?  x.Grade.LKSchoolStage.ArabicName : "",
                                LKSchoolStageNameEn = x.Grade != null ?  x.Grade.LKSchoolStage.EnglishName : "",
                                Status = x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault() != null ?(int) x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault().Status : -1 ,
                                CreatedBy = new CreatedBy()
                                {
                                    CreatedById = x.CreatedById,

                                }
                            }).ToList();


            if (!list.Any())
                return ResponseResult<GetStudentAttendanceBySchoolBranchIdDto>.Success(null, _localizer["RETRIEVED_SUCCESSFULLY"]);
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

            var response = new GetStudentAttendanceBySchoolBranchIdDto
            {
                StudentsAttends = list,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize,
                TotalAttendance = totalAttendance,
                TotalAbsence = totalAbsence,
                TotalDelay = totalDelay,
                AttendancePercentage = attendancePercentage
            };

            return ResponseResult<GetStudentAttendanceBySchoolBranchIdDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
