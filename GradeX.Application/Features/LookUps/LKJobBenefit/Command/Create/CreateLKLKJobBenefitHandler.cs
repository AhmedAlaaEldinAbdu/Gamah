using GradeX.Application.Features.LKJobBenefit.Commands.Create;
using GradeX.Application.Features.LKJobBenefit.Queries.GetById;

namespace GradeX.Application.Features.LKLevels.Commands.Create

{
    public class CreateLKLKJobBenefitHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator
        , IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateLKJobBenefitCommand, ResponseResult<LKJobBenefitDto>>
    {
        public async Task<ResponseResult<LKJobBenefitDto>> Handle(CreateLKJobBenefitCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Domain.Entities.LookUps.LKJobBenefit>(request.Dto);

            entity.IsSeed = false;

            await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKJobBenefit>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetLKJobBenefitByIdQuery { Id = entity.Id });

            return ResponseResult<LKJobBenefitDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
