using GradeX.Application.Features.Students.Queries.GetById;

namespace GradeX.Application.Features.Students.Commands.Update
{
    public class UpdateStudentHandler(
        IUploadService _uploadService, IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateStudentCommand, ResponseResult<StudentDto>>
    {
        public async Task<ResponseResult<StudentDto>> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Students.Student>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<StudentDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);
            entity.ProfilePicture = request.ProfilePicturePath;

            if (request.Dto.ProfilePicture != null)
            {
                entity.ProfilePicture = await _uploadService.UploadImageAsync(request.Dto.ProfilePicture, "Students/Images");
            }

            await _unitOfWork.Repository<Domain.Entities.Students.Student>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentByIdQuery { Id = entity.Id });

            return ResponseResult<StudentDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}