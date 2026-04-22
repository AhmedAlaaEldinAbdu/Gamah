
namespace GradeX.Application.Features.RegistrationAdvertisements.Queries.GetAll
{
    public class GetAllRegistrationAdvertisementHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllRegistrationAdvertisementsQuery, ResponseResult<GetAllRegistrationAdvertisementDto>>
    {


        public async Task<ResponseResult<GetAllRegistrationAdvertisementDto>> Handle(GetAllRegistrationAdvertisementsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<RegistrationAdvertisement>()
                       .GetAllAsTracking(x=>
                       x.SchoolBranchesId==request.SchoolBranchesId &&

                                    (!request.StartDate.HasValue || x.StartDate.Date >= request.StartDate.Value.Date) &&
                    (!request.EndDate.HasValue || x.EndDate.Date <= request.EndDate.Value.Date), 
                request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new RegistrationAdvertisementDto
                      {
                          Id = x.Id,
                          EndDate= x.EndDate,
                          StartDate= x.StartDate,
                          SchoolBranchesId=request.SchoolBranchesId,
                          Status= x.Status,
                          LKSchoolStages= x.RegistrationAdvertisementSchoolStages.Select(s => new LKSchoolStageAdvertisement
                          {
                              LKSchoolStageId = s.LKSchoolStageId,
                              StageNameAr = s.LKSchoolStage.ArabicName,
                              StageNameEn = s.LKSchoolStage.EnglishName
                          }).ToList()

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