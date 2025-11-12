using GradeX.Application.Features.Books.Queries.GetById;

namespace GradeX.Application.Features.Books.Commands.Create

{
    public class CreateBookHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateBookCommand, ResponseResult<BookDto>>
    {


        public async Task<ResponseResult<BookDto>> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {


            var entity = _mapper.Map<Book>(request.Dto);


            await _unitOfWork.Repository<Book>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetBookByIdQuery { Id = entity.Id });

            return ResponseResult<BookDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
