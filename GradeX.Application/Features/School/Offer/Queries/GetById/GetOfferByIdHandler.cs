
namespace GradeX.Application.Features.Offers.Queries.GetById
{
    public class GetOfferByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetOfferByIdQuery, ResponseResult<OfferDto>>
    {


        public async Task<ResponseResult<OfferDto>> Handle(GetOfferByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Offer>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new OfferDto
                            {
                                Id = x.Id,
                                SchoolBranchId = x.SchoolBrancheId,
                                StartDate = x.StartDate,
                                Amount = x.Amount,
                                ApplyOn = x.ApplyOn,
                                EndDate = x.EndDate,
                                IsActive = x.IsActive,
                                NameAr = x.NameAr,
                                NameEn = x.NameEn,
                                MatchAllConditions = x.MatchAllConditions,
                                OfferType = x.OfferType,
                                Percentage = x.Percentage,
                                Conditions = x.Conditions.Select(c => new OfferConditionDto
                                {
                                    Id = c.Id,
                                    Field = c.Field,
                                    Operator = c.Operator,
                                    Value = c.Value,
                                }).ToList()
                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<OfferDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<OfferDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}