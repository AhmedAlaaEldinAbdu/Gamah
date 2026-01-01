
namespace GradeX.Application.Features.Messages.Queries.GetAll
{
    public class GetAllMessageHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllMessagesQuery, ResponseResult<GetAllMessageDto>>
    {


        public async Task<ResponseResult<GetAllMessageDto>> Handle(GetAllMessagesQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Message>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new MessageDto
                      {
                          Id = x.Id,

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllMessageDto>.Error("NOT_FOUND");


            var response = new GetAllMessageDto
            {
                MessageDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllMessageDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}