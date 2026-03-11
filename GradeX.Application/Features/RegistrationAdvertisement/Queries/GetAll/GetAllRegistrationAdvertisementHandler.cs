
namespace GradeX.Application.Features.RegistrationAdvertisements.Queries.GetAll
{
    public class GetAllRegistrationAdvertisementHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllRegistrationAdvertisementsQuery, ResponseResult<GetAllRegistrationAdvertisementDto>>
    {


        public async Task<ResponseResult<GetAllRegistrationAdvertisementDto>> Handle(GetAllRegistrationAdvertisementsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<RegistrationAdvertisement>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new RegistrationAdvertisementDto
                      {
                          Id = x.Id,
                          EndDate= x.EndDate,
                          StartDate= x.StartDate,
                          LKSchoolStageId= x.LKSchoolStageId,
                          StageNameAr=x.LKSchoolStage.ArabicName,
                          StageNameEn=x.LKSchoolStage.EnglishName,
                          Status= x.Status,

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllRegistrationAdvertisementDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllRegistrationAdvertisementDto
            {
                RegistrationAdvertisementDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllRegistrationAdvertisementDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}