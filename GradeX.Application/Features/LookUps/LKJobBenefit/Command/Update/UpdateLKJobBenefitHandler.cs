using GradeX.Application.Features.LKJobBenefit.Queries.GetById;

namespace GradeX.Application.Features.LKJobBenefit.Commands.Update
{
    public class UpdateLKJobBenefitHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator
        , IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateLKJobBenefitCommand, ResponseResult<LKJobBenefitDto>>
    {
        public async Task<ResponseResult<LKJobBenefitDto>> Handle(UpdateLKJobBenefitCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKJobBenefit>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<LKJobBenefitDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKJobBenefit>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetLKJobBenefitByIdQuery { Id = entity.Id });

            return ResponseResult<LKJobBenefitDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}