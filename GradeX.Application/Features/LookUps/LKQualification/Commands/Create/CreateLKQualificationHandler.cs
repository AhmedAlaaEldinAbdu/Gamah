using GradeX.Application.Features.LKQualifications.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.LKQualifications.Commands.Create

{
    public class CreateLKQualificationHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator,
         IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateLKQualificationCommand, ResponseResult<LKQualificationDto>>
    {
        public async Task<ResponseResult<LKQualificationDto>> Handle(CreateLKQualificationCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<LKQualification>(request.Dto);

            entity.IsSeed = false;

            await _unitOfWork.LKRepository<LKQualification>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetLKQualificationByIdQuery { Id = entity.Id });

            return ResponseResult<LKQualificationDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
