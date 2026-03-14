
namespace GradeX.Application.Features.SystemSettings.Queries.GetById
{
    public class GetAcademicSystemByIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetSystemSettingByIdQuery, Ardalis.Result.Result<SystemSettingDto>>
    {


        public async Task<Ardalis.Result.Result<SystemSettingDto>> Handle(GetSystemSettingByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<SystemSetting>()
    .GetAllAsTracking(x => x.Id == request.Id)
    .Select(x => new SystemSettingDto
    {
        OtpDuration = x.OtpDuration,
        SchoolDistance = x.SchoolDistance,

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