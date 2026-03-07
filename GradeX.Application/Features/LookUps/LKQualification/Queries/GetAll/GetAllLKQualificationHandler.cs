namespace GradeX.Application.Features.LKQualifications.Queries.GetAll
{
    public class GetAllLKQualificationHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllLKQualificationsQuery, ResponseResult<GetAllLKQualificationDto>>
    {
        public async Task<ResponseResult<GetAllLKQualificationDto>> Handle(GetAllLKQualificationsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.LKRepository<LKQualification>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new LKQualificationDto
                      {
                          Id = x.Id,
                          NameAr = x.ArabicName,
                          NameEn = x.EnglishName
                      })
                        .ToList();

            if (!items.Any())
                return ResponseResult<GetAllLKQualificationDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllLKQualificationDto
            {
                LKQualificationDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllLKQualificationDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}