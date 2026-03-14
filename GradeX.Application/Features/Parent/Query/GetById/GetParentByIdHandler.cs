using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Dto;
using GradeX.Domain.Entities.Parents;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.Parent.Query.GetById
{
 
        public class GetParentByIdHandler(IStringLocalizer<SharedResource> _localizer,IUnitOfWork _unitOfWork ,ICurrentUser _currentUser) : IRequestHandler<GetParentByIdQuery, ResponseResult<GetParentByIdDto>>
        {


            public async Task<ResponseResult<GetParentByIdDto>> Handle(GetParentByIdQuery request, CancellationToken cancellationToken)
            {
                try
                {
                var lang = request.Language?.ToLower() ?? "ar";

                var userId = string.IsNullOrWhiteSpace(request.Id)
                    ? _currentUser.Id.ToString()
                    : request.Id;

                var entity = _unitOfWork.Repository<Domain.Entities.Parents.Parent>().GetAllAsTracking(x=>x.UserId== userId)
                                              .Select(x => new GetParentByIdDto
                                                {
                                                    Id = x.User.Id,
                                                    ParentId=x.Id,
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
                                                    PictureProfilePath=x.PictureProfilePath,
                                                    EducationalCustodyPath=x.EducationalCustodyPath,
                                                    RelationshipType = x.RelationshipType,


                                                }).FirstOrDefault();



                    if (entity == null)
                        return ResponseResult<GetParentByIdDto>.Error(_localizer["NOT_FOUND"]);


                    return ResponseResult<GetParentByIdDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

    }

