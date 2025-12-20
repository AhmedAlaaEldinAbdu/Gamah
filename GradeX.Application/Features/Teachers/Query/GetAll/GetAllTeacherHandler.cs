using GradeX.Application.Features.Teachers.Dto;

namespace GradeX.Application.Features.Teachers.Query.GetAll
{
    public class GetAllTeacherHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllTeacherQuery, ResponseResult<GetAllTeacherDto>>
    {


        public async Task<ResponseResult<GetAllTeacherDto>> Handle(GetAllTeacherQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = request.Language?.ToLower() ?? "ar";

            var items = _unitOfWork.Repository<Teacher>()
                       .GetAllAsTracking(x=>x.SchoolBrancheId==request.SchoolBranchId,request.PageIndex, request.PageSize, ref pagination)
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
                          BerthDate = x.BerthDate,
                          Job = x.Job,
                          NationalityId = x.NationalityId,
                          NationalityName = lang == "en" ? x.Nationality.EnglishName : x.Nationality.ArabicName,

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllTeacherDto>.Error("NOT_FOUND");


            var response = new GetAllTeacherDto
            {
                Teachers = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllTeacherDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}