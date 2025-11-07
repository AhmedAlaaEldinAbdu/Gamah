using GradeX.Application.Features.Parent.Dto;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.Parent.Query.GetById
{
 
        public class GetParentByIdHandler(UserManager<ApplicationUser> _userManager) : IRequestHandler<GetParentByIdQuery, Ardalis.Result.Result<GetParentByIdDto>>
        {


            public async Task<Ardalis.Result.Result<GetParentByIdDto>> Handle(GetParentByIdQuery request, CancellationToken cancellationToken)
            {
                try
                {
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
                            CityName=x.City.ArabicName,
                            RegionName=x.Region.ArabicName,
                            CountryName=x.lKCountries.ArabicName,
                            DistrictName=x.DistrictName,
                            Latitude=x.Latitude,
                            LocationUrl=x.LocationUrl,
                            Longitude=x.Longitude,
                            StreetName  =x.StreetName,
                            UserType =x.userType,
                            
                        }

                        ).FirstOrDefaultAsync();






                    if (entity == null)
                        return Ardalis.Result.Result.Error("NOT_FOUND");


                    return Ardalis.Result.Result.Success(entity, "RETRIEVED_SUCCESSFULLY");
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

    }

