using GradeX.Application.Features.Books.Queries.GetBookGradeById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Books.Commands.Update
{
    public class UpdateBookHandler(IUnitOfWork _unitOfWork, 
        IMapper _mapper, IMediator _mediator,
        IWebHostEnvironment _hosting) : IRequestHandler<UpdateBookCommand, ResponseResult<BookGradeDto>>
    {
        public async Task<ResponseResult<BookGradeDto>> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Book>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<BookGradeDto>.Error("NOT_FOUND");

            _mapper.Map(request.Dto, entity);
            entity.FilePath = request.FilePath;
            if (request.Dto.FilePath != null)
            {
                entity.FilePath = await Upload.UploadImage(
                    request.Dto.FilePath,
                    _hosting,
                    $"Classrooms/{request.Dto.Name}/Files"
               );
            }

            await _unitOfWork.Repository<Book>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetBookGradeByIdQuery { Id = entity.Id });

            return ResponseResult<BookGradeDto>.Success(dto.Data, "UPDATED_SUCCESSFULLY");

        }
    }

}