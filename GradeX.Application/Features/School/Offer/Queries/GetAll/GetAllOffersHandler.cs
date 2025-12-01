

using GradeX.Application.Features.School.Offer.Dtos;
using GradeX.Domain.Entities.LookUps;

namespace GradeX.Application.Features.School.Offer.Queries.GetAll
{
    public class GetAllOffersHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllOffersQuery, ResponseResult<GetAllOffersDto>>
    {
        public async Task<ResponseResult<GetAllOffersDto>> Handle(GetAllOffersQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Domain.Entities.School.Offer>()
                        .GetAllAsTracking(x =>
                             x.SchoolBrancheId == request.Request.SchoolBrancheId
                             && x.IsDeleted == false
                             && (string.IsNullOrEmpty(request.Request.Search) || x.NameAr.Contains(request.Request.Search) || x.NameEn.Contains(request.Request.Search))
                             && (request.Request.IsActive == null || x.IsActive == request.Request.IsActive)          
                             , request.Request.PageIndex, request.Request.PageSize, ref pagination)

                      .Select(x => new OfferDto
                      {
                          Id = x.Id,
                          NameAr = x.NameAr ?? "",
                          NameEn = x.NameEn ?? "",
                          Amount = x.Amount,
                          EndDate = x.EndDate,
                          StartDate = x.StartDate,
                          IsActive = x.IsActive,
                          OfferType = x.OfferType,
                          Percentage = x.Percentage,
                          SchoolBrancheId = x.SchoolBrancheId
                      })
                        .ToList();

            if (!items.Any())
                return ResponseResult<GetAllOffersDto>.Error("NOT_FOUND");


            var response = new GetAllOffersDto
            {
                Offers = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllOffersDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }
}
