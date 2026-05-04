using GradeX.Application.Features.Parent.Dto;

namespace GradeX.Application.Features.Parent.Query.GetById
{
    public class GetParentByIdHandler(
        IStringLocalizer<SharedResource> _localizer, IUnitOfWork _unitOfWork, ICurrentUser _currentUser,
        ICurrentLanguage _currentLanguage, UrlHelperService _urlHelperService)
        : IRequestHandler<GetParentByIdQuery, ResponseResult<GetParentByIdDto>>
    {
        public async Task<ResponseResult<GetParentByIdDto>> Handle(GetParentByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var lang = _currentLanguage.Language;

                var userId = string.IsNullOrWhiteSpace(request.Id)
                    ? _currentUser.Id.ToString()
                    : request.Id;

                var entity = _unitOfWork.Repository<Domain.Entities.Parents.Parent>().GetAllAsTracking(x => x.UserId == userId)
                    .Select(x => new GetParentByIdDto
                    {
                        Id = x.User.Id,
                        ParentId = x.Id,
                        FullName = x.User.FullName,
                        CountryCode = x.User.CountryCode,
                        PhoneNumber = x.User.PhoneNumber,
                        Email = x.User.Email,
                        appLanguage = x.User.appLanguage,
                        BuildingNumber = x.User.BuildingNumber,
                        CityId = x.User.CityId,
                        CityName = lang.Localize(x.User.City.ArabicName ?? "", x.User.City.EnglishName ?? ""),
                        RegionId = x.User.RegionId,
                        RegionName = lang.Localize(x.User.Region.ArabicName ?? "", x.User.Region.EnglishName ?? ""),
                        LKCountryId = x.User.LKCountryId,
                        CountryName = lang.Localize(x.User.lKCountries.ArabicName ?? "", x.User.lKCountries.EnglishName ?? ""),
                        NationalityId = x.NationalityId ?? null,
                        NationalityName = x.NationalityId != null ? lang.Localize(x.Nationality.ArabicName ?? "", x.Nationality.EnglishName ?? "") : null,  
                        PostalCode = x.PostalCode,
                        IdentityType = x.IdentityType,
                        DistrictName = x.User.DistrictName,
                        Latitude = x.User.Latitude,
                        LocationUrl = x.User.LocationUrl,
                        Longitude = x.User.Longitude,
                        StreetName = x.User.StreetName,
                        UserType = x.User.userType,
                        PhoneNumberConfirmed = x.User.PhoneNumberConfirmed,
                        Token = "",
                        PictureProfilePath = x.PictureProfilePath,
                        EducationalCustodyPath = x.EducationalCustodyPath,
                        ContractPdfUrl = _urlHelperService.ToFullUrl(x.ContractPdfUrl) ?? null,
                        RelationshipType = x.RelationshipType,
                        NationalId = x.Students
                        .Where(s => s.ParentNationalId != null)
                        .Select(s => s.ParentNationalId)
                        .FirstOrDefault()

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

