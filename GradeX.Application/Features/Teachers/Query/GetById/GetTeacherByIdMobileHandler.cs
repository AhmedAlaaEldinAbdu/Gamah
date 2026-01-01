using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
using SystemException = GradeX.Application.Common.Response.Exceptions.SystemException;

namespace GradeX.Application.Features.Teachers.Query.GetById
{
    public class GetTeacherByIdMobileHandler(
        UserManager<ApplicationUser> userManager,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
        : IRequestHandler<GetTeacherByIdMobileQuery, TeacherResponseResult<GetTeacherByIdDto>>
    {
        public async Task<TeacherResponseResult<GetTeacherByIdDto>> Handle(
            GetTeacherByIdMobileQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                var lang = request.Language?.ToLower() ?? "ar";

                var entity = unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                    .GetAllAsNoTracking(x => x.UserId == request.UserId)
                    .Select(x => new GetTeacherByIdDto
                    {
                        TeacherId = x.Id,
                        UserId = x.UserId,
                        FullName = x.User.FullName,
                        CountryCode = x.User.CountryCode,
                        PhoneNumber = x.User.PhoneNumber,
                        Email = x.User.Email,
                        appLanguage = x.User.appLanguage,

                        BuildingNumber = x.User.BuildingNumber,
                        CityId = x.User.CityId,
                        CityName = x.User.City == null
                            ? string.Empty
                            : (lang == "en"
                                ? x.User.City.EnglishName
                                : x.User.City.ArabicName),

                        RegionId = x.User.RegionId,
                        RegionName = x.User.Region == null
                            ? string.Empty
                            : (lang == "en"
                                ? x.User.Region.EnglishName
                                : x.User.Region.ArabicName),

                        LKCountryId = x.User.LKCountryId,
                        CountryName = x.User.lKCountries == null
                            ? string.Empty
                            : (lang == "en"
                                ? x.User.lKCountries.EnglishName
                                : x.User.lKCountries.ArabicName),

                        DistrictName = x.User.DistrictName,
                        Latitude = x.User.Latitude,
                        Longitude = x.User.Longitude,
                        LocationUrl = x.User.LocationUrl,
                        StreetName = x.User.StreetName,

                        UserType = x.User.userType,
                        PhoneNumberConfirmed = x.User.PhoneNumberConfirmed,

                        Token = string.Empty,

                        BerthDate = x.BerthDate,
                        Job = x.Job,

                        NationalityId = x.NationalityId,
                        NationalityName = x.Nationality == null
                            ? string.Empty
                            : (lang == "en"
                                ? x.Nationality.EnglishName
                                : x.Nationality.ArabicName)
                    })
                    .FirstOrDefault();

                if (entity == null)
                    throw new NotFoundException("Teacher not found");

                return TeacherResponseResult<GetTeacherByIdDto>
                    .Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (NotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new SystemException("AnErrorOccurred", ex);
            }
        }
    }
}