namespace GradeX.Application.Features.LKQualifications.Queries.GetById
{
    public class GetLKQualificationByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetLKQualificationByIdQuery, ResponseResult<LKQualificationDto>>
    {
        public async Task<ResponseResult<LKQualificationDto>> Handle(GetLKQualificationByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.LKRepository<LKQualification>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new LKQualificationDto
                            {
                                Id = x.Id,
                                NameEn = x.EnglishName,
                                NameAr = x.ArabicName
                            })
                            .FirstOrDefaultAsync(cancellationToken);

                if (entity == null)
                    return ResponseResult<LKQualificationDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<LKQualificationDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}