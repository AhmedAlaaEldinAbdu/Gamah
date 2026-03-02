using GradeX.Application.Features.Students.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Students.Commands.Create

{
    public class CreateStudentHandler(
        IUploadService _uploadService, IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateStudentCommand, ResponseResult<StudentDto>>
    {
        public async Task<ResponseResult<StudentDto>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Domain.Entities.Students.Student>(request.Dto);

            if (request.Dto.ProfilePicture != null)
            {
                entity.ProfilePicture = await _uploadService.UploadImageAsync(request.Dto.ProfilePicture, "Students/Images");
            }
            await _unitOfWork.Repository<Domain.Entities.Students.Student>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentByIdQuery { Id = entity.Id });

            return ResponseResult<StudentDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
