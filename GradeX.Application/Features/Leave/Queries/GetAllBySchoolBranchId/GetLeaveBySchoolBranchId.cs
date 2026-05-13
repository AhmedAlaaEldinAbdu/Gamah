
namespace GradeX.Application.Features.Leaves.Queries.GetAll
{
    public class GetLeaveBySchoolBranchIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetLeaveBySchoolBranchIdQuery, Ardalis.Result.Result<GetAllLeaveDto>>
    {


        public async Task<Ardalis.Result.Result<GetAllLeaveDto>> Handle(GetLeaveBySchoolBranchIdQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var schoolcountry = _unitOfWork.Repository<SchoolBranches>()
                .GetAllAsTracking(x => x.Id == request.SchoolBrancheId)
                .Select(x =>

                    x.LKCountryId
                ).FirstOrDefault();
            var items = _unitOfWork.Repository<Leave>()
                .GetAllAsTracking(x => x.LKCountryId == schoolcountry&&x.LeaveCategory== LeaveCategory.Official)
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