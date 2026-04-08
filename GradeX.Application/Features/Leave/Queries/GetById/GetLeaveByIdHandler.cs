
namespace GradeX.Application.Features.Leaves.Queries.GetById
{
    public class GetAcademicSystemByIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetLeaveByIdQuery, Ardalis.Result.Result<LeaveDto>>
    {


        public async Task<Ardalis.Result.Result<LeaveDto>> Handle(GetLeaveByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Leave>()
    .GetAllAsTracking(x => x.Id == request.Id)
    .Select(x => new LeaveDto
    {
        Id = x.Id,
        StartDate= x.StartDate,
        EndDate= x.EndDate,
        FileName = x.FileName,
        FilePath = x.FilePath,
        ReasonAr= x.ReasonAr,
        ReasonEN= x.ReasonEN,
        Day= x.Day,
        LeaveCategory=x.LeaveCategory.ToString(),
        LKCountryId = x.LKCountryId,
        CountryNameAR = x.LKCountry.ArabicName,
        CountryNameEN=x.LKCountry.EnglishName,

    })
    .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);


                return Ardalis.Result.Result.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}