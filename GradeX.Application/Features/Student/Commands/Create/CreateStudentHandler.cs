using GradeX.Application.Features.Students.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Students.Commands.Create

{
    public class CreateStudentHandler(IWebHostEnvironment _hosting,IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateStudentCommand, ResponseResult<StudentDto>>
    {


        public async Task<ResponseResult<StudentDto>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {


            var entity = _mapper.Map<Domain.Entities.Students.Student>(request.Dto);

            if (request.Dto.ProfilePicture != null)
            {
                entity.ProfilePicture = await Upload.UploadImage(request.Dto.ProfilePicture, _hosting, "Students/Images");
            }
            await _unitOfWork.Repository<Domain.Entities.Students.Student>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentByIdQuery { Id = entity.Id });

            return ResponseResult<StudentDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
