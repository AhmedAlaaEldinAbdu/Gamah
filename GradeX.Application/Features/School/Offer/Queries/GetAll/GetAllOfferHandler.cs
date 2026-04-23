
namespace GradeX.Application.Features.Offers.Queries.GetAll
{
    public class GetAllOfferHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllOffersQuery, ResponseResult<GetAllOfferDto>>
    {


        public async Task<ResponseResult<GetAllOfferDto>> Handle(GetAllOffersQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Offer>()
                       .GetAllAsTracking(x=>x.SchoolBrancheId==request.SchoolBranchId
                       &&(request.IsActive == null || x.IsActive == request.IsActive)
                       &&(string.IsNullOrEmpty(request.Search) || x.NameAr.Contains(request.Search) || x.NameEn.Contains(request.Search))
                       , request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new OfferDto
                      {
                          Id = x.Id,
                          SchoolBranchId=x.SchoolBrancheId,
                          StartDate= x.StartDate,
                          Amount= x.Amount,
                          ApplyOn= x.ApplyOn,
                          EndDate= x.EndDate,
                          IsActive= x.IsActive,
                          NameAr= x.NameAr,
                          NameEn= x.NameEn,
                          MatchAllConditions= x.MatchAllConditions,
                          OfferType= x.OfferType,
                          Percentage= x.Percentage,
                          Conditions=x.Conditions.Select(c=> new OfferConditionDto
                          {
                              Id=c.Id,
                              Field=c.Field,
                              Operator=c.Operator,
                              Value=c.Value,
                          }).ToList()
                          

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllOfferDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllOfferDto
            {
                OfferDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllOfferDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}