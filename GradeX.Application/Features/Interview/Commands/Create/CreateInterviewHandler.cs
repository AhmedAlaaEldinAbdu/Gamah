using GradeX.Application.Features.Interviews.Queries.GetById;

namespace GradeX.Application.Features.Interviews.Commands.Create

{
    public class CreateInterviewHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateInterviewCommand, ResponseResult<InterviewDto>>
    {
        public async Task<ResponseResult<InterviewDto>> Handle(CreateInterviewCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Interview>(request.Dto);

            await _unitOfWork.Repository<Interview>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetInterviewByIdQuery { Id = entity.Id });

            return ResponseResult<InterviewDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
