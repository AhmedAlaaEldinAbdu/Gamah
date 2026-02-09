using GradeX.Application.Common.Exceptions;
using GradeX.Application.Helpers;
using GradeX.Infrastructure.Interfaces;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Query.GetMyApplicationJob.GetAll
{
    public class GetMyApplicationJobHandler(IUnitOfWork _unitOfWork, ICurrentUser _requestInfo, 
        ICurrentLanguage _currentLanguage)
        : IRequestHandler<GetMyApplicationJobQuery, TeacherResponseResult<GetMyApplicationJobResponse>>
    {
        public async Task<TeacherResponseResult<GetMyApplicationJobResponse>> Handle(GetMyApplicationJobQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var lang = _currentLanguage.Language;

            var teacherUserId = _requestInfo.Id.ToString();
            DateTime? start = null;
            DateTime? endExclusive = null;

            var today = DateTime.Today;

            if (request.DateFilterType.HasValue)
            {
                switch (request.DateFilterType.Value)
                {
                    case DateFilterType.Today:
                        start = today;
                        endExclusive = today.AddDays(1);
                        break;

                    case DateFilterType.ThisWeek:
                        var diff = (7 + (int)today.DayOfWeek - (int)DayOfWeek.Sunday) % 7;
                        start = today.AddDays(-diff);
                        endExclusive = start.Value.AddDays(7);
                        break;

                    case DateFilterType.ThisMonth:
                        start = new DateTime(today.Year, today.Month, 1);
                        endExclusive = start.Value.AddMonths(1);
                        break;

                    case DateFilterType.SpecificDate:
                        var d = (request.SpecificDate ?? today).Date;
                        start = d;
                        endExclusive = d.AddDays(1);
                        break;
                }
            }



            var items = _unitOfWork.Repository<ApplicationsJobAdvertisement>() 
                .GetAll(
                    where: x =>
                        x.Teacher.UserId == teacherUserId && 
                        (
                            request.ApplicationStatus == null ||
                            request.ApplicationStatus.Count == 0 ||
                            request.ApplicationStatus.Contains(x.ApplicationStatus) 
                        ) &&
                        (
                            !start.HasValue || (x.Created >= start.Value && x.Created < endExclusive!.Value)
                        ) && (
                string.IsNullOrEmpty(request.SchoolName) ||
                x.JobAdvertisement.SchoolBranches.School.NameAr.Contains(request.SchoolName) ||
                x.JobAdvertisement.SchoolBranches.School.NameEn.Contains(request.SchoolName)
            ),
                    pageNumber: request.PageIndex,
                    pageSize: request.PageSize,
                    ref pagination,
                    orderBy: x => x.Created,  
                    descending: true
                )
                .Select(x => new GetMyApplicationJobDto
                {
                    Id = x.Id,
                    SchoolBranchId = x.JobAdvertisement.SchoolBranchesId,
                    SchoolName = lang.Localize(
                    x.JobAdvertisement.SchoolBranches.School.NameAr,
                    x.JobAdvertisement.SchoolBranches.School.NameEn),

                    MaterialId = x.JobAdvertisement.MaterialId,
                    MaterialName = x.JobAdvertisement.Material == null
                    ? null
                    : lang.Localize(
                        x.JobAdvertisement.Material.Name,
                        x.JobAdvertisement.Material.NameEn
                    ),

                    Status = x.ApplicationStatus, 
                    WorkShedule = x.JobAdvertisement.WorkShedule, 
                    Date = x.Created, 

                    Stages = x.JobAdvertisement.JobAdvertisementSchoolStage 
                        .Select(s => new ApplicationJobStageDto
                        {
                            Id = s.LKSchoolStageId,     
                            NameAr = s.LKSchoolStage.ArabicName, 
                            NameEn = s.LKSchoolStage.EnglishName  
                        })
                        .ToList()
                })
                .ToList();

            if (!items.Any())
                 throw new NotFoundException("NOT_FOUND");

            var response = new GetMyApplicationJobResponse
            {
                ApplicationJob = items,

                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return TeacherResponseResult<GetMyApplicationJobResponse>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }


}
