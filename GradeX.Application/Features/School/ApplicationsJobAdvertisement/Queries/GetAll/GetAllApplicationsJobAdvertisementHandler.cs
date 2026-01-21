using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Queries.GetAll
{
    public class GetAllApplicationsJobAdvertisementHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetAllApplicationsJobAdvertisementQuery, ResponseResult<GetAllApplicationsJobAdvertisementDto>>
    {
        public async Task<ResponseResult<GetAllApplicationsJobAdvertisementDto>> Handle(GetAllApplicationsJobAdvertisementQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var LKQualificationId = request.Request.LKQualificationId ?? Guid.Empty;
            var list = _unitOfWork.Repository<Domain.Entities.School.ApplicationsJobAdvertisement>()
                .GetAllAsTracking(x =>
                x.JobAdvertisementId == request.Request.JobAdvertisementId
                && (request.Request.ApplicationStatus != null ? x.ApplicationStatus == request.Request.ApplicationStatus : x.ApplicationStatus == ApplicationStatus.Pending)
                && x.IsDeleted == false
                && (string.IsNullOrEmpty(request.Request.Search) || x.Teacher.User.FullName.Contains(request.Request.Search))
                && (request.Request.WorkShedule == null || x.WorkShedule == request.Request.WorkShedule)
                && (request.Request.NationalityId == null || x.Teacher.NationalityId == request.Request.NationalityId)
                && (request.Request.LKQualificationId == null || x.Teacher.Qualifications.Select(x => x.Id).ToList().Contains(LKQualificationId))
                && (request.Request.ExperienceYears == null || x.ExperienceYears == request.Request.ExperienceYears)
                , request.Request.PageIndex, request.Request.PageSize, ref pagination)
                .Select(x => new ApplicationsJobAdvertisementDto()
                {
                    Id = x.Id,
                    FullName = x.Teacher.User.FullName ?? "",
                    PhoneNumber = x.Teacher.User.PhoneNumber ?? "",
                    Email = x.Teacher.User.Email ?? "",
                    ApplicationStatus = x.ApplicationStatus,
                    ExperienceYears = x.ExperienceYears,
                    JobAdvertisementId = x.JobAdvertisementId,
                    ResumeFile = x.UseProfileResume ? x.Teacher.ResumeFile : x.ResumeFile,
                    WorkShedule = x.WorkShedule,
                    WorksInAnotherSchool = x.WorksInAnotherSchool,
                    TransferDuration = x.TransferDuration,
                    TeacherId = x.TeacherId,
                    UseProfileResume = x.UseProfileResume,
                    LKCountryId = x.Teacher.User.LKCountryId,
                    lKCountryNameAr = x.Teacher.User.lKCountries.ArabicName ?? "",
                    lKCountryNameEn = x.Teacher.User.lKCountries.EnglishName ?? "",
                    LKSchoolStageId = x.LKSchoolStageId,
                    LKSchoolStageNameAr = x.LKSchoolStage.ArabicName ?? "",
                    LKSchoolStageNameEn = x.LKSchoolStage.EnglishName ?? "",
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
                    MeetingLink = x.MeetingLink ?? "",
                    lKQualificationDtos = x.Teacher.Qualifications.Where(x => !x.IsDeleted)
                     .Select(x => new Dto.QualificationDto()
                     {
                         ArabicName = x.LKQualification.ArabicName ?? "",
                         EnglishName = x.LKQualification.EnglishName ?? "",
                         Id = x.Id,

                     }).ToList()
                }).ToList();


            if (!list.Any())
                return ResponseResult<GetAllApplicationsJobAdvertisementDto>.Error("NOT_FOUND");


            var response = new GetAllApplicationsJobAdvertisementDto
            {
                ApplicationsJobAdvertisementDtos = list,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllApplicationsJobAdvertisementDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }
}
