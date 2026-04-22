
namespace GradeX.Application.Features.RegistrationAdvertisements.Queries.GetById
{
    public class GetRegistrationAdvertisementByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetRegistrationAdvertisementByIdQuery, ResponseResult<RegistrationAdvertisementDto>>
    {


        public async Task<ResponseResult<RegistrationAdvertisementDto>> Handle(GetRegistrationAdvertisementByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<RegistrationAdvertisement>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new RegistrationAdvertisementDto
                            {
                                Id = x.Id,
                                EndDate = x.EndDate,
                                StartDate = x.StartDate,
                                SchoolBranchesId=x.SchoolBranchesId,
                                LKSchoolStages = x.RegistrationAdvertisementSchoolStages.Select(s => new LKSchoolStageAdvertisement
                                {
                                    LKSchoolStageId = s.LKSchoolStageId,
                                    StageNameAr = s.LKSchoolStage.ArabicName,
                                    StageNameEn = s.LKSchoolStage.EnglishName
                                }).ToList(),
                                Status = x.Status,

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<RegistrationAdvertisementDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<RegistrationAdvertisementDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}