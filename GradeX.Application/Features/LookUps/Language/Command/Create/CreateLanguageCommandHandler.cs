using GradeX.Application.Features.LookUps.Language.Dtos;
using GradeX.Application.Features.LookUps.Language.Queries.GetById;

namespace GradeX.Application.Features.LookUps.Language.Command.Create
{
    public class CreateLanguageCommandHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateLanguageCommand, ResponseResult<LanguageDto>>
    {
        public async Task<ResponseResult<LanguageDto>> Handle(CreateLanguageCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Domain.Entities.LookUps.LKLanguage>(request.Dto);


            await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKLanguage>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = _mediator.Send(new GetLanguageByIdQuery { Id = entity.Id });

            return Ardalis.Result.Result.Success(dto.Result, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
