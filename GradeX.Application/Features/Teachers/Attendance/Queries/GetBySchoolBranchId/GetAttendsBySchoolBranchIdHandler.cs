

using GradeX.Application.Features.Teachers.Attendance.Dto;

namespace GradeX.Application.Features.Teachers.Attendance.Queries.GetBySchoolBranchId
{
    public class GetAttendsBySchoolBranchIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAttendsBySchoolBranchIdQuery, ResponseResult<GetAttendsBySchoolBranchIdDto>>
    {
        public async Task<ResponseResult<GetAttendsBySchoolBranchIdDto>> Handle(GetAttendsBySchoolBranchIdQuery request, CancellationToken cancellationToken)
        {
            var today = DateTime.Now;
            var pagination = new PaginationResultDto();
            var classRoomId = request.Request.ClassroomId ?? Guid.Empty;
            var list = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>().GetAll(x =>
                        !x.IsDeleted
                        && x.SchoolBrancheId == request.Request.SchoolBrancheId
                        && (request.Request.Status == null || x.Attendances.Where(x=> x.Date.Date == today.Date).FirstOrDefault().Status == request.Request.Status)
                      // && (request.Request.Date != null ? x.Date.Date == request.Request.Date.Value.Date : x.Date.Date == DateTime.Now.Date)
                        //  && (request.Request.Gender == null || x.Teacher.User. == request.Request.Date.Value.Date)
                        && (request.Request.LKSchoolStageId == null || x.ApplicationsJobAdvertisements.Where(x => x.ApplicationStatus == ApplicationStatus.Accept && x.JobAdvertisement.SchoolBranchesId == request.Request.SchoolBrancheId).Select(x => x.LKSchoolStageId).Contains(request.Request.LKSchoolStageId))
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
                                LKSchoolStageId = x.ApplicationsJobAdvertisements.Where(x => x.ApplicationStatus == ApplicationStatus.Accept && x.JobAdvertisement.SchoolBranchesId == request.Request.SchoolBrancheId).Select(x => x.LKSchoolStageId).FirstOrDefault(),
                                LKSchoolStageNameAr = x.ApplicationsJobAdvertisements.Where(x => x.ApplicationStatus == ApplicationStatus.Accept && x.JobAdvertisement.SchoolBranchesId == request.Request.SchoolBrancheId).Select(x => x.LKSchoolStage.ArabicName ?? "").FirstOrDefault(),
                                LKSchoolStageNameEn = x.ApplicationsJobAdvertisements.Where(x => x.ApplicationStatus == ApplicationStatus.Accept && x.JobAdvertisement.SchoolBranchesId == request.Request.SchoolBrancheId).Select(x => x.LKSchoolStage.EnglishName ?? "").FirstOrDefault(),
                                Status = x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault() != null ?(int) x.Attendances.Where(x => x.Date.Date == today.Date).FirstOrDefault().Status : -1 ,
                                CreatedBy = new CreatedBy()
                                {
                                    CreatedById = x.CreatedById,

                                }
                            }).ToList();


            if (!list.Any())
                return ResponseResult<GetAttendsBySchoolBranchIdDto>.Error("NOT_FOUND");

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
            };

            return ResponseResult<GetAttendsBySchoolBranchIdDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }
}
