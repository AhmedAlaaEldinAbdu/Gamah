using GradeX.Application.Features.Interviews.Queries.GetById;

namespace GradeX.Application.Features.Interviews.Commands.Update
{
    public class UpdateInterviewHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateInterviewCommand, ResponseResult<InterviewDto>>
    {
        public async Task<ResponseResult<InterviewDto>> Handle(UpdateInterviewCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Interview>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<InterviewDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.Repository<Interview>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetInterviewByIdQuery { Id = entity.Id });

            return ResponseResult<InterviewDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}