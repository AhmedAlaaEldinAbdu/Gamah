using GradeX.Application.Features.LookUps.Language.Dtos;
using GradeX.Application.Features.LookUps.Language.Queries.GetById;

namespace GradeX.Application.Features.LookUps.Language.Command.Update
{
    public class UpdateLanguageCommandHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator
        , IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateLanguageCommand, ResponseResult<LanguageDto>>
    {
        public async Task<ResponseResult<LanguageDto>> Handle(UpdateLanguageCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKLanguage>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<LanguageDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKLanguage>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = _mediator.Send(new GetLanguageByIdQuery { Id = entity.Id });

            return Ardalis.Result.Result.Success(dto.Result, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}
