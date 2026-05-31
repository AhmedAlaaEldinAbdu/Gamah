using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestsApplyJobAdvertisment.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestsApplyJobAdvertisment.Query.GetAll
{
    public class GetAllTeacherRequestsApplyJobAdvertismentHandler(
        IUnitOfWork _unitOfWork,
        ICurrentLanguage _currentLanguage,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllTeacherRequestsApplyJobAdvertismentQuery, ResponseResult<GetAllTeacherRequestsApplyJobAdvertismentDto>>
    {
        public async Task<ResponseResult<GetAllTeacherRequestsApplyJobAdvertismentDto>> Handle(
            GetAllTeacherRequestsApplyJobAdvertismentQuery request,
            CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = _currentLanguage.Language;

            var items = _unitOfWork.Repository<ApplicationsJobAdvertisement>()
                .GetAll(
                    where: a =>
                        a.JobAdvertisement.SchoolBranchesId == request.SchoolBranchId &&

                        (request.ApplicationStatus == null ||
                        a.ApplicationStatus == request.ApplicationStatus) &&

                        (request.JobAdvertismentId == null ||
                         a.JobAdvertisementId == request.JobAdvertismentId) &&

                        (request.WorkShedule == null ||
                         a.JobAdvertisement.WorkShedule == request.WorkShedule) &&

                        (request.QualificationId == null ||
                         a.JobAdvertisement.JobAdvertisementQualifications
                             .Any(q => q.Id == request.QualificationId)) &&

                        (request.YearsExperience == null ||
                         a.JobAdvertisement.YearsExperience >= request.YearsExperience) &&

                        (request.NationalityId == null ||
                         a.JobAdvertisement.Nationality == Nationality.All ||
                         (a.JobAdvertisement.Nationality == Nationality.DeterminNationality &&
                          a.JobAdvertisement.JobAdvertisementCountries
                              .Any(c => c.LKCountryId == request.NationalityId))),

                    pageNumber: request.PageNumber,
                    pageSize: request.PageSize,
                    ref pagination,
                    orderBy: a => a.Created,
                    descending: true
                )
                .Select(a => new TeacherRequestsApplyJobAdvertismentDto
                {
                    ApplicationJobAdvertismentId = a.Id,
                    JobAdvertismentId = a.JobAdvertisementId,
                    JobAdvertismentNameAr = a.JobAdvertisement.Name,
                    JobAdvertismentNameEn = a.JobAdvertisement.NameEn,

                    TeacherId = a.TeacherId ?? Guid.Empty,
                    TeacherFullName = a.Teacher.User.FullName,
                    TeacherEmail = a.Teacher.User.Email,
                    TeacherPhoneNumber = a.Teacher.User.PhoneNumber,

                    YearsExperience = a.JobAdvertisement.YearsExperience,
                    ResumeFile = a.UseProfileResume
                                            ? a.ResumeFile
                                            : a.Teacher.ResumeFile,

                    WorkShedule = a.JobAdvertisement.WorkShedule,

                    Address = $"{a.JobAdvertisement.SchoolBranches.City} - {a.JobAdvertisement.SchoolBranches.Region} - {a.JobAdvertisement.SchoolBranches.Street}",

                    LKCountryId = a.Teacher.Nationality.Id,
                    LKCountryNameAr = a.JobAdvertisement.SchoolBranches.LKCountry.ArabicName,
                    LKCountryNameEn = a.JobAdvertisement.SchoolBranches.LKCountry.EnglishName,

                    NationalityId = a.Teacher.NationalityId,
                    NationalityNameAr = a.Teacher.Nationality.ArabicName,
                    NationalityNameEn = a.Teacher.Nationality.EnglishName,

                    Nationality = a.JobAdvertisement.Nationality,

                    JobAdvertisementCountries = a.JobAdvertisement.JobAdvertisementCountries
                        .Select(c => new TeacherRequestsApplyJobAdvertismentCountryDto
                        {
                            Id = c.LKCountryId,
                            NameAr = c.LKCountries.ArabicName,
                            NameEn = c.LKCountries.EnglishName
                        }).ToHashSet(),

                    JobAdvertisementQualifications = a.JobAdvertisement.JobAdvertisementQualifications
                        .Select(q => new TeacherRequestsApplyJobAdvertismentQualificationDto
                        {
                            Id = q.Id,
                            NameAr = q.LKQualification.ArabicName ?? "",
                            NameEn = q.LKQualification.EnglishName ?? ""
                        }).ToHashSet(),
                })
                .ToList();

            var response = new GetAllTeacherRequestsApplyJobAdvertismentDto
            {
                TeacherRequestsApplyJobAdvertisments = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize,
            };

            return ResponseResult<GetAllTeacherRequestsApplyJobAdvertismentDto>
                .Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}