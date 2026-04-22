using GradeX.Application.Features.RegistrationAdvertisements.Queries.GetById;

namespace GradeX.Application.Features.RegistrationAdvertisements.Commands.Update
{
    public class UpdateRegistrationAdvertisementHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, IMediator _mediator) : IRequestHandler<UpdateRegistrationAdvertisementCommand, ResponseResult<RegistrationAdvertisementDto>>
    {


        public async Task<ResponseResult<RegistrationAdvertisementDto>> Handle(UpdateRegistrationAdvertisementCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<RegistrationAdvertisement>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<RegistrationAdvertisementDto>.Error(_localizer["NOT_FOUND"]);

                
            entity.EndDate=request.Dto.EndDate;
            entity.StartDate=request.Dto.StartDate;
            entity.SchoolBranchesId=request.Dto.SchoolBranchesId;

            await _unitOfWork.Repository<RegistrationAdvertisementSchoolStage>().DeleteRangeAsync(entity.RegistrationAdvertisementSchoolStages);

            foreach (var stageId in request.Dto.LKSchoolStageIds)
            {
                entity.RegistrationAdvertisementSchoolStages.Add(new RegistrationAdvertisementSchoolStage
                {
                    LKSchoolStageId = stageId
                });
            }



            await _unitOfWork.Repository<RegistrationAdvertisement>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetRegistrationAdvertisementByIdQuery { Id = entity.Id });

            return ResponseResult<RegistrationAdvertisementDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}