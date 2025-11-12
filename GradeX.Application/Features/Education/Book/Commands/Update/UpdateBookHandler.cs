using GradeX.Application.Features.Books.Queries.GetById;

namespace GradeX.Application.Features.Books.Commands.Update
{
    public class UpdateBookHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<UpdateBookCommand, ResponseResult<BookDto>>
    {


        public async Task<ResponseResult<BookDto>> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Book>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<BookDto>.Error("NOT_FOUND");

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.Repository<Book>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetBookByIdQuery { Id = entity.Id });

            return ResponseResult<BookDto>.Success(dto.Data, "UPDATED_SUCCESSFULLY");

        }
    }

}