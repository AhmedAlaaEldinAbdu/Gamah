using GradeX.Application.Features.Classrooms.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Classrooms.Commands.Create
{
    public class CreateClassroomHandler(
        IUnitOfWork _unitOfWork,
        IMapper _mapper,
        IMediator _mediator,
        IWebHostEnvironment _hosting
    ) : IRequestHandler<CreateClassroomCommand, ResponseResult<List<ClassroomDto>>>
    {
        public async Task<ResponseResult<List<ClassroomDto>>> Handle(CreateClassroomCommand request, CancellationToken cancellationToken)
        {
            var resultList = new List<ClassroomDto>();

            foreach (var dto in request.Dtos)
            {
                var entity = _mapper.Map<Classroom>(dto);

                if (dto.Image != null)
                {
                    entity.ImagePath = await Upload.UploadImage(dto.Image, _hosting, "Classrooms/Images");
                }

                await _unitOfWork.Repository<Classroom>().AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var result = await _mediator.Send(new GetClassroomByIdQuery { Id = entity.Id });
                if (result.Data != null)
                    resultList.Add(result.Data);
            }

            await _unitOfWork.CommitAsync();

            return ResponseResult<List<ClassroomDto>>.Success(resultList, "ADDED_SUCCESSFULLY");
        }
    }
}
