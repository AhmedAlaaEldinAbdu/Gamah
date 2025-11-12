
namespace GradeX.Application.Features.Books.Queries.GetById
{
    public class GetAcademicSystemByIdQueryHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetBookByIdQuery, ResponseResult<BookDto>>
    {


        public async Task<ResponseResult<BookDto>> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Book>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new BookDto
                            {
                                Id = x.Id,

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<BookDto>.Error("NOT_FOUND");


                return ResponseResult<BookDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}