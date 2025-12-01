
using GradeX.Application.Features.School.Offer.Dtos;
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.School.Offer.Queries.GetById
{
    public class GetOfferByIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetOfferByIdQuery, ResponseResult<OfferDto>>
    {
        public async Task<ResponseResult<OfferDto>> Handle(GetOfferByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Domain.Entities.School.Offer>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new OfferDto
                            {
                                Id = x.Id,
                                NameAr = x.NameAr ??"",
                                NameEn = x.NameEn ??"",
                                Amount = x.Amount,
                                EndDate = x.EndDate,
                                StartDate = x.StartDate,
                                IsActive = x.IsActive,
                                OfferType = x.OfferType,
                                Percentage = x.Percentage,
                                SchoolBrancheId = x.SchoolBrancheId
                            })
                            .FirstOrDefaultAsync(cancellationToken);

                if (entity == null)
                    return ResponseResult<OfferDto>.Error("NOT_FOUND");


                return ResponseResult<OfferDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
