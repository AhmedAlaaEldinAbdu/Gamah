using GradeX.Application.Common.Helpers;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;
using System.Collections.Generic;

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Queries.GetById
{
    public class GetApplicationsJobAdvertisementByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetApplicationsJobAdvertisementByIdQuery, ResponseResult<ApplicationsJobAdvertisementDto>>
    {
        public async Task<ResponseResult<ApplicationsJobAdvertisementDto>> Handle(GetApplicationsJobAdvertisementByIdQuery request, CancellationToken cancellationToken)
        {

            var entity = _unitOfWork.Repository<Domain.Entities.School.ApplicationsJobAdvertisement>()
                 .GetAllAsTracking(x => x.Id == request.Id && x.IsDeleted == false)
                 .Select(x => new ApplicationsJobAdvertisementDto()
                 {
                     Id = x.Id,
                     FullName = x.Teacher.User.FullName ?? "",
                     PhoneNumber = x.Teacher.User.PhoneNumber ?? "",
                     Email = x.Teacher.User.Email ?? "",
                     ApplicationStatus = x.ApplicationStatus,
                    // ExperienceYears = x.ExperienceYears,
                     JobAdvertisementId = x.JobAdvertisementId,
                     ProfessionalLicenseFile = x.ProfessionalLicenseFile,
                     ResumeFile = x.UseProfileResume ? x.Teacher.ResumeFile : x.ResumeFile,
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
                     lKQualificationDtos = x.Teacher.Qualifications.Where(x => !x.IsDeleted)
                     .Select(x => new Dto.QualificationDto()
                     {
                         ArabicName = x.LKQualification.ArabicName ?? "",
                         EnglishName = x.LKQualification.EnglishName ?? "",
                         Id = x.Id
                     }).ToList()
                 }).FirstOrDefault();

            if (entity == null)
                return ResponseResult<ApplicationsJobAdvertisementDto>.Error(_localizer["NOT_FOUND"]);

                var experiences = _unitOfWork
                    .Repository<Experaince>()
                    .GetAllAsTracking(e => e.TeacherId == entity.TeacherId && !e.IsDeleted)
                    .ToList();

                entity.ExperienceYears =
                    ExperienceHelper.CalculateExperienceYears(experiences);
            


            return ResponseResult<ApplicationsJobAdvertisementDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
