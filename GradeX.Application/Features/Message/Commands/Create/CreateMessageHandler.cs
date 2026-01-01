using GradeX.Application.Features.Messages.Queries.GetById;

namespace GradeX.Application.Features.Messages.Commands.Create

{
    public class CreateMessageHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateMessageCommand, ResponseResult<MessageDto>>
    {


        public async Task<ResponseResult<MessageDto>> Handle(CreateMessageCommand request, CancellationToken cancellationToken)
        {


            var entity = _mapper.Map<Message>(request.Dto);


            await _unitOfWork.Repository<Message>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetMessageByIdQuery { Id = entity.Id });

            return ResponseResult<MessageDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
