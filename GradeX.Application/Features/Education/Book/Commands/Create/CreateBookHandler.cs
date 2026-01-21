using GradeX.Application.Features.Books.Queries.GetBookGradeById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Books.Commands.Create
{
    public class CreateBookHandler(IUnitOfWork _unitOfWork, 
        IMapper _mapper, IMediator _mediator,
        IWebHostEnvironment _hosting) : IRequestHandler<CreateBookCommand, ResponseResult<BookGradeDto>>
    {
        public async Task<ResponseResult<BookGradeDto>> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;

            // نحاول نلاقي BookGrade موجود لنفس Grade و Material
            var bookGradeRepo = _unitOfWork.Repository<BookGrade>();
            var existingBookGrade = await bookGradeRepo.GetAllAsTracking()
                .FirstOrDefaultAsync(
                bg => bg.GradeId == dto.GradeId && bg.MaterialId == dto.MaterialId);

            // لو مش موجود، نعمل BookGrade جديد
            if (existingBookGrade == null)
            {
                existingBookGrade = new BookGrade
                {
                    GradeId = dto.GradeId,
                    MaterialId = dto.MaterialId,
                    Number = dto.Number,
                    PackageType = dto.PackageType,
                    priceView = dto.PriceView
                };
                
                await bookGradeRepo.AddAsync(existingBookGrade);
                await _unitOfWork.SaveChangesAsync();
            }

            // إنشاء الكتاب نفسه
            var book = _mapper.Map<Book>(dto);
            if (dto.FilePath != null)
            {
                book.FilePath = await Upload.UploadFileSmartAsync(dto.FilePath, _hosting, $"Books/{request.Dto.Name}/Files");
            }
            book.BookGradeId = existingBookGrade.Id;

            await _unitOfWork.Repository<Book>().AddAsync(book);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var bookDto = await _mediator.Send(new GetBookGradeByIdQuery { Id = book.Id });
            return ResponseResult<BookGradeDto>.Success(bookDto.Data, "ADDED_SUCCESSFULLY");
        }
    }

}
