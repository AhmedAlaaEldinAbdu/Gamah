using GradeX.Application.Features.Messages.Queries.GetById;

namespace GradeX.Application.Features.Messages.Commands.Update
{
    public class UpdateMessageHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<UpdateMessageCommand, ResponseResult<MessageDto>>
    {


        public async Task<ResponseResult<MessageDto>> Handle(UpdateMessageCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Message>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<MessageDto>.Error("NOT_FOUND");

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.Repository<Message>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetMessageByIdQuery { Id = entity.Id });

            return ResponseResult<MessageDto>.Success(dto.Data, "UPDATED_SUCCESSFULLY");

        }
    }

}