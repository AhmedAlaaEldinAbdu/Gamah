using GradeX.Application.Features.Classrooms.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Classrooms.Commands.Update
{
    public class UpdateClassroomHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IWebHostEnvironment _hosting) : IRequestHandler<UpdateClassroomCommand, ResponseResult<ClassroomDto>>
    {


        public async Task<ResponseResult<ClassroomDto>> Handle(UpdateClassroomCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Classroom>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<ClassroomDto>.Error("NOT_FOUND");

            _mapper.Map(request.Dto, entity);
            entity.ImagePath = request.ImagePath;
            if (request.Dto.Image != null)
            {
                entity.ImagePath = await Upload.UploadImage(
                    request.Dto.Image,
                    _hosting,
                    "Classrooms/Images"
               );
            }


            await _unitOfWork.Repository<Classroom>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetClassroomByIdQuery { Id = entity.Id });

            return ResponseResult<ClassroomDto>.Success(dto.Data, "UPDATED_SUCCESSFULLY");

        }
    }

}