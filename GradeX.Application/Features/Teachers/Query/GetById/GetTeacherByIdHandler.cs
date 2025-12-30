using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.Teachers.Query.GetById
{
    public class GetTeacherByIdHandler(UserManager<ApplicationUser> _userManager, IUnitOfWork _unitOfWork, ICurrentUser _currentUser) : IRequestHandler<GetTeacherByIdQuery, ResponseResult<GetTeacherByIdDto>>
    {


        public async Task<ResponseResult<GetTeacherByIdDto>> Handle(GetTeacherByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var lang = request.Language?.ToLower() ?? "ar";

             

                var entity = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>().GetAllAsTracking(x => x.Id == request.Id)
                                              .Select(x => new GetTeacherByIdDto
                                              {
                                                  Id = x.Id,
                                                  FullName = x.User.FullName,
                                                  CountryCode = x.User.CountryCode,
                                                  PhoneNumber = x.User.PhoneNumber,
                                                  Email = x.User.Email,
                                                  appLanguage = x.User.appLanguage,
                                                  BuildingNumber = x.User.BuildingNumber,
                                                  CityId = x.User.CityId,
                                                  CityName = lang == "en" ? x.User.City.EnglishName : x.User.City.ArabicName,
                                                  RegionId = x.User.RegionId,
                                                  RegionName = lang == "en" ? x.User.Region.EnglishName : x.User.Region.ArabicName,
                                                  LKCountryId = x.User.LKCountryId,
                                                  CountryName = lang == "en" ? x.User.lKCountries.EnglishName : x.User.lKCountries.ArabicName,
                                                  DistrictName = x.User.DistrictName,
                                                  Latitude = x.User.Latitude,
                                                  LocationUrl = x.User.LocationUrl,
                                                  Longitude = x.User.Longitude,
                                                  StreetName = x.User.StreetName,
                                                  UserType = x.User.userType,
                                                  PhoneNumberConfirmed = x.User.PhoneNumberConfirmed,
                                                  Token = "",
                                             //    PictureProfilePath = x.PictureProfilePath,
                                                    BerthDate=x.BerthDate,
                                                    Job=x.Job,
                                                    NationalityId=x.NationalityId,
                                                    NationalityName= lang == "en" ? x.Nationality.EnglishName : x.Nationality.ArabicName,



                                              }).FirstOrDefault();



                if (entity == null)
                    throw new NotFoundException("Not Found");


                return ResponseResult<GetTeacherByIdDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}
