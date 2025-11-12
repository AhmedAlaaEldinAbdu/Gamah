
namespace GradeX.Application.Features.Books.Queries.GetAll
{
    public class GetAllBookHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllBooksQuery, ResponseResult<GetAllBookDto>>
    {


        public async Task<ResponseResult<GetAllBookDto>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Book>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new BookDto
                      {
                          Id = x.Id,

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllBookDto>.Error("NOT_FOUND");


            var response = new GetAllBookDto
            {
                BookDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllBookDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}