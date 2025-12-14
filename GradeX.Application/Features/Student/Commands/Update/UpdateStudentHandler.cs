using GradeX.Application.Features.Students.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Students.Commands.Update
{
    public class UpdateStudentHandler(IWebHostEnvironment _hosting,IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<UpdateStudentCommand, ResponseResult<StudentDto>>
    {


        public async Task<ResponseResult<StudentDto>> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Students.Student>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<StudentDto>.Error("NOT_FOUND");

            _mapper.Map(request.Dto, entity);
            entity.ProfilePicture = request.ProfilePicturePath;

            if (request.Dto.ProfilePicture != null)
            {
                entity.ProfilePicture = await Upload.UploadImage(request.Dto.ProfilePicture, _hosting, "Students/Images");
            }

            await _unitOfWork.Repository<Domain.Entities.Students.Student>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentByIdQuery { Id = entity.Id });

            return ResponseResult<StudentDto>.Success(dto.Data, "UPDATED_SUCCESSFULLY");

        }
    }

}