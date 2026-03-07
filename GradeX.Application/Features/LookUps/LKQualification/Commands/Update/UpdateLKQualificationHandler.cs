using GradeX.Application.Features.LKQualifications.Queries.GetById;

namespace GradeX.Application.Features.LKQualifications.Commands.Update
{
    public class UpdateLKQualificationHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateLKQualificationCommand, ResponseResult<LKQualificationDto>>
    {
        public async Task<ResponseResult<LKQualificationDto>> Handle(UpdateLKQualificationCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<LKQualification>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<LKQualificationDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.LKRepository<LKQualification>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetLKQualificationByIdQuery { Id = entity.Id });

            return ResponseResult<LKQualificationDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}