using GradeX.Application.Features.LKTeacherLevels.Queries.GetById;

namespace GradeX.Application.Features.LKTeacherLevels.Commands.Update
{
    public class UpdateLKTeacherLevelHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateLKTeacherLevelCommand, ResponseResult<LKTeacherLevelDto>>
    {


        public async Task<ResponseResult<LKTeacherLevelDto>> Handle(UpdateLKTeacherLevelCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.LKRepository<LKTeacherLevel>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<LKTeacherLevelDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.LKRepository<LKTeacherLevel>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetLKTeacherLevelByIdQuery { Id = entity.Id });

            return ResponseResult<LKTeacherLevelDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}