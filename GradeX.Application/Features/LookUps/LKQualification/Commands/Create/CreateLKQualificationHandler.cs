using GradeX.Application.Features.LKQualifications.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.LKQualifications.Commands.Create

{
    public class CreateLKQualificationHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator,
        IWebHostEnvironment _hosting)
        : IRequestHandler<CreateLKQualificationCommand, ResponseResult<LKQualificationDto>>
    {
        public async Task<ResponseResult<LKQualificationDto>> Handle(CreateLKQualificationCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<LKQualification>(request.Dto);



            entity.IsSeed = false;
            if (request.Dto.certificateUrl != null)
            {
                entity.certificateUrl = await Upload.UploadFileSmartAsync(request.Dto.certificateUrl, _hosting, "Certificate/URL");
            }

            await _unitOfWork.LKRepository<LKQualification>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetLKQualificationByIdQuery { Id = entity.Id });

            return ResponseResult<LKQualificationDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
