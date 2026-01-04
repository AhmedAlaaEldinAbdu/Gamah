using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.Teachers.Query.AppConfig
{
    public class GetAppConfigHandler(IUnitOfWork _unitOfWork) :
    IRequestHandler<GetAppConfigQuery, TeacherResponseResult<GetAppConfigResponse>>
    {
        public async Task<TeacherResponseResult<GetAppConfigResponse>> Handle(
            GetAppConfigQuery request,
            CancellationToken cancellationToken)
        {
            var lang = request.Language?.ToLower() ?? "ar";

            // LKCountries
            var countries = _unitOfWork
                .LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>()
                .GetAllAsNoTracking(x => true)
                .Select(x => new AppConfigCountryDto
                {
                    Id = x.Id,
                    Name = lang == "en" ? x.EnglishName : x.ArabicName
                })
                .ToList();

            // Materials
            var materials = _unitOfWork
                .Repository<GradeX.Domain.Entities.Education.Material>()
                .GetAllAsNoTracking(x => x.IsSeed == true)
                .Select(x => new AppConfigMaterialDto
                {
                    Id = x.Id,
                    Name = lang == "en"? x.NameEn : x.Name
                })
                .ToList();

            if (!countries.Any() && !materials.Any())
                throw new NotFoundException("NOT_FOUND");

            var response = new GetAppConfigResponse
            {
                Countries = countries,
                Materials = materials
            };

            return TeacherResponseResult<GetAppConfigResponse>.Success(response, "");
        }
    }
}
