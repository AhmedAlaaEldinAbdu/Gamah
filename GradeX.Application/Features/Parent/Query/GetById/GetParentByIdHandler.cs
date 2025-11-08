using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Dto;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.Parent.Query.GetById
{
 
        public class GetParentByIdHandler(UserManager<ApplicationUser> _userManager) : IRequestHandler<GetParentByIdQuery, ResponseResult<GetParentByIdDto>>
        {


            public async Task<ResponseResult<GetParentByIdDto>> Handle(GetParentByIdQuery request, CancellationToken cancellationToken)
            {
                try
                {
                var lang = request.Language?.ToLower() ?? "ar";

                var entity = await _userManager.Users
                    .Where(x=>x.Id == request.Id)
                        .Select(x => new GetParentByIdDto
                        {
                            Id= x.Id,
                            FullName= x.FullName,
                            CountryCode= x.CountryCode,
                            PhoneNumber= x.PhoneNumber,
                            Email= x.Email,
                            appLanguage =x.appLanguage,
                            BuildingNumber=x.BuildingNumber,
                            CityId= x.CityId,
                            CityName=lang=="en"? x.City.EnglishName : x.City.ArabicName,
                            RegionId= x.RegionId,
                            RegionName= lang == "en" ? x.Region.EnglishName :x.Region.ArabicName,
                            LKCountryId=x.LKCountryId,
                            CountryName=lang == "en" ? x.lKCountries.EnglishName : x.lKCountries.ArabicName,
                            DistrictName=x.DistrictName,
                            Latitude=x.Latitude,
                            LocationUrl=x.LocationUrl,
                            Longitude=x.Longitude,
                            StreetName  =x.StreetName,
                            UserType =x.userType,
                            PhoneNumberConfirmed=x.PhoneNumberConfirmed,
                            Token=""
                            
                        }

                        ).FirstOrDefaultAsync(cancellationToken);






                    if (entity == null)
                        return ResponseResult<GetParentByIdDto>.Error("NOT_FOUND");


                    return ResponseResult<GetParentByIdDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

    }

