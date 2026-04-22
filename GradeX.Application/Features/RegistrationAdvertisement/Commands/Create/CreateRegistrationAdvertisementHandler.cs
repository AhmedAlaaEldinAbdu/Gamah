using GradeX.Application.Features.RegistrationAdvertisements.Queries.GetById;

namespace GradeX.Application.Features.RegistrationAdvertisements.Commands.Create

{
    public class CreateRegistrationAdvertisementHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, IMediator _mediator) : IRequestHandler<CreateRegistrationAdvertisementCommand, ResponseResult<RegistrationAdvertisementDto>>
    {


        public async Task<ResponseResult<RegistrationAdvertisementDto>> Handle(CreateRegistrationAdvertisementCommand request, CancellationToken cancellationToken)
        {


            var entity = new RegistrationAdvertisement
            {
                StartDate = request.Dto.StartDate,
                EndDate = request.Dto.EndDate,
                SchoolBranchesId = request.Dto.SchoolBranchesId,
            };

            foreach (var stageId in request.Dto.LKSchoolStageIds)
            {
                entity.RegistrationAdvertisementSchoolStages.Add(new RegistrationAdvertisementSchoolStage
                {
                    LKSchoolStageId = stageId
                });
            }
            await _unitOfWork.Repository<RegistrationAdvertisement>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetRegistrationAdvertisementByIdQuery { Id = entity.Id });

            return ResponseResult<RegistrationAdvertisementDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
