
namespace GradeX.Application.Features.LKJobBenefit.Queries.GetById
{
    public class GetLKJobBenefitByIdHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetLKJobBenefitByIdQuery, ResponseResult<LKJobBenefitDto>>
    {
        public async Task<ResponseResult<LKJobBenefitDto>> Handle(GetLKJobBenefitByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKJobBenefit>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new LKJobBenefitDto
                            {
                                Id = x.Id,
                                NameEn = x.EnglishName,
                                NameAr = x.ArabicName
                            })
                            .FirstOrDefaultAsync(cancellationToken);


                if (entity == null)
                    return ResponseResult<LKJobBenefitDto>.Error("NOT_FOUND");


                return ResponseResult<LKJobBenefitDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}