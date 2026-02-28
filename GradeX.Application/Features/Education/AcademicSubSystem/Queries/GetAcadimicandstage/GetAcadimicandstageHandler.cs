using GradeX.Application.Features.Education.AcademicSubSystem.Dtos;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Queries.GetAcadimicandstage
{
    public class GetAcadimicandstageHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAcadimicandstageQuery, ResponseResult<AcadimicandstageDto>>
    {
        public async Task<ResponseResult<AcadimicandstageDto>> Handle(GetAcadimicandstageQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var lang = request.Language?.ToLower() ?? "ar";

                var response = new AcadimicandstageDto();
                response.AcadimicSyatem = _unitOfWork.Repository<Domain.Entities.Education.AcademicSystem>().GetAllNoTracking()
                    .Select(x => new Acadimicsystemdto
                    {
                        Id = x.Id,
                        Name = lang == "en" ? x.NameEn : x.NameAr
                    })
                    .ToList();
                response.Stage = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKSchoolStage>().GetAllNoTracking()
                   .Select(x => new Satgedto
                   {
                       Id = x.Id,
                       Name = lang == "en" ? x.EnglishName : x.ArabicName
                   })
                   .ToList();



                if (response == null)
                    return ResponseResult<AcadimicandstageDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<AcadimicandstageDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}
