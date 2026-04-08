
namespace GradeX.Application.Features.Leaves.Queries.GetAll
{
    public class GetAllLeaveHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllLeavesQuery, Ardalis.Result.Result<GetAllLeaveDto>>
    {


        public async Task<Ardalis.Result.Result<GetAllLeaveDto>> Handle(GetAllLeavesQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Leave>()
                .GetAllAsTracking(x => !request.LKCountryId.HasValue || x.LKCountryId == request.LKCountryId
                                        , request.PageIndex,request.PageSize,ref pagination)
                  .Select(x => new LeaveDto
                  {
                      Id = x.Id,
                      StartDate = x.StartDate,
                      EndDate = x.EndDate,
                      FileName = x.FileName,
                      FilePath = x.FilePath,
                      ReasonAr = x.ReasonAr,
                      ReasonEN = x.ReasonEN,
                      Day = x.Day,
                      LeaveCategory = x.LeaveCategory.ToString(),
                      LKCountryId= x.LKCountryId,
                      CountryNameAR = x.LKCountry.ArabicName,
                      CountryNameEN = x.LKCountry.EnglishName,

                  })
                    .ToList();



            if (!items.Any())
                return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllLeaveDto
            {
                LeaveDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return Ardalis.Result.Result.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}