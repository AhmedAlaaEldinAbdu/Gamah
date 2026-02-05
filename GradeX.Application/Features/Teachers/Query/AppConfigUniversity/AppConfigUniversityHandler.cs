using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.Teachers.Query.AppConfigUniversity
{
    public class AppConfigUniversityHandler(IUnitOfWork _unitOfWork) :
        IRequestHandler<AppConfigUniversityQuery, TeacherResponseResult<AppConfigUniversityResponse>>
    {
        public async Task<TeacherResponseResult<AppConfigUniversityResponse>> Handle(AppConfigUniversityQuery request, CancellationToken cancellationToken)
        {
            var lang = request.Language?.ToLower() ?? "ar";

            //Unirversities
            var universities = _unitOfWork
                .LKRepository<GradeX.Domain.Entities.LookUps.LKUniversity>()
                .GetAllAsNoTracking(x => x.IsSeed == true &&
                (!request.CountrtyId.HasValue || x.CountryId == request.CountrtyId))
                .Select(x => new AppConfigUniversityDto
                {
                    LKUniversityId = x.Id,
                    UniversityName = lang == "en" ? x.EnglishName : x.ArabicName
                })
                .ToList();
            if (!universities.Any())
                throw new NotFoundException("NOT_FOUND");
            var response = new AppConfigUniversityResponse
            {
                Universities = universities
            };

            return TeacherResponseResult<AppConfigUniversityResponse>.Success(response, "");
        }
    }
}
