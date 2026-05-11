using GradeX.Application.Common.Helpers;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Queries.GetAll
{
    public class GetAllApplicationsJobAdvertisementHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllApplicationsJobAdvertisementQuery, ResponseResult<GetAllApplicationsJobAdvertisementDto>>
    {
        public async Task<ResponseResult<GetAllApplicationsJobAdvertisementDto>> Handle(
            GetAllApplicationsJobAdvertisementQuery request,
            CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var LKQualificationId = request.Request.LKQualificationId ?? Guid.Empty;

            // =========================
            // 1️⃣ Query الأساسي + Pagination
            // =========================
            var list = _unitOfWork
                .Repository<Domain.Entities.School.ApplicationsJobAdvertisement>()
                .GetAllAsTracking(
                    x =>
                        x.JobAdvertisementId == request.Request.JobAdvertisementId
                        && (request.Request.ApplicationStatus != null
                            ? x.ApplicationStatus == request.Request.ApplicationStatus
                            : x.ApplicationStatus == ApplicationStatus.Pending)
                        && !x.IsDeleted
                        && (string.IsNullOrEmpty(request.Request.Search)
                            || x.Teacher.User.FullName.Contains(request.Request.Search))
                        && (request.Request.WorkShedule == null
                            || x.JobAdvertisement.WorkShedule == request.Request.WorkShedule)
                        && (request.Request.NationalityId == null
                            || x.Teacher.NationalityId == request.Request.NationalityId)
                        && (request.Request.LKQualificationId == null
                            || x.Teacher.Qualifications.Select(q => q.Id)
                                .Contains(LKQualificationId)),
                    request.Request.PageIndex,
                    request.Request.PageSize,
                    ref pagination
                )
                .Select(x => new ApplicationsJobAdvertisementDto
                {
                    Id = x.Id,
                    FullName = x.Teacher.User.FullName ?? "",
                    PhoneNumber = x.Teacher.User.PhoneNumber ?? "",
                    Email = x.Teacher.User.Email ?? "",
                    ApplicationStatus = x.ApplicationStatus,

                    JobAdvertisementId = x.JobAdvertisementId,
                    ResumeFile = x.UseProfileResume ? x.Teacher.ResumeFile : x.ResumeFile,
                    ProfessionalLicenseFile = x.ProfessionalLicenseFile,
                    WorkShedule = x.JobAdvertisement.WorkShedule,
                    TeacherId = x.TeacherId,
                    UseProfileResume = x.UseProfileResume,

                    LKCountryId = x.Teacher.User.LKCountryId,
                    lKCountryNameAr = x.Teacher.User.lKCountries.ArabicName ?? "",
                    lKCountryNameEn = x.Teacher.User.lKCountries.EnglishName ?? "",

                    NationalityId = x.Teacher.NationalityId,
                    NationalityNameAr = x.Teacher.Nationality.ArabicName ?? "",
                    NationalityNameEn = x.Teacher.Nationality.EnglishName ?? "",

                    CityId = x.Teacher.User.CityId,
                    CityNameAr = x.Teacher.User.City.ArabicName ?? "",
                    CityNameEn = x.Teacher.User.City.EnglishName ?? "",

                    RegionId = x.Teacher.User.RegionId,
                    RegionNameAr = x.Teacher.User.Region.ArabicName ?? "",
                    RegionNameEn = x.Teacher.User.Region.EnglishName ?? "",

                    StreetName = x.Teacher.User.StreetName ?? "",
                    BuildingNumber = x.Teacher.User.BuildingNumber ?? "",
                    DistrictName = x.Teacher.User.DistrictName ?? "",

                    lKQualificationDtos = x.Teacher.Qualifications
                        .Where(q => !q.IsDeleted)
                        .Select(q => new QualificationDto
                        {
                            Id = q.Id,
                            ArabicName = q.LKQualification.ArabicName ?? "",
                            EnglishName = q.LKQualification.EnglishName ?? ""
                        })
                        .ToList()
                })
                .ToList();

            if (!list.Any())
                return ResponseResult<GetAllApplicationsJobAdvertisementDto>.Error(_localizer["NOT_FOUND"]);

            // =========================
            // 2️⃣ حساب ExperienceYears بدون تكرار
            // =========================
            foreach (var item in list)
            {
                var experiences = _unitOfWork
                    .Repository<Experaince>()
                    .GetAllAsTracking(e => e.TeacherId == item.TeacherId && !e.IsDeleted)
                    .ToList();

                item.ExperienceYears =
                    ExperienceHelper.CalculateExperienceYears(experiences);
            }

            // =========================
            // 3️⃣ فلتر ExperienceYears (بعد الحساب)
            // =========================
            if (request.Request.ExperienceYears != null)
            {
                list = list
                    .Where(x => x.ExperienceYears >= request.Request.ExperienceYears)
                    .ToList();

                pagination.TotalItems = list.Count;
                pagination.TotalPages = (int)Math.Ceiling(list.Count / (double)pagination.PageSize);
            }

            // =========================
            // 4️⃣ Response
            // =========================
            var response = new GetAllApplicationsJobAdvertisementDto
            {
                ApplicationsJobAdvertisementDtos = list,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllApplicationsJobAdvertisementDto>
                .Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
