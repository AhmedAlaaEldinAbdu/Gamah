
namespace GradeX.Application.Features.Messages.Queries.GetById
{
    public class GetMessageByIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetMessageByIdQuery, ResponseResult<MessageDto>>
    {


        public async Task<ResponseResult<MessageDto>> Handle(GetMessageByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Message>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new MessageDto
                            {
                                Id = x.Id,

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<MessageDto>.Error("NOT_FOUND");


                return ResponseResult<MessageDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}