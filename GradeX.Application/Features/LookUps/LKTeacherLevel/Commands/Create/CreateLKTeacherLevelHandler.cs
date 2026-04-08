using GradeX.Application.Features.LKTeacherLevels.Queries.GetById;

namespace GradeX.Application.Features.LKTeacherLevels.Commands.Create

{
    public class CreateLKTeacherLevelHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateLKTeacherLevelCommand, ResponseResult<LKTeacherLevelDto>>
    {


        public async Task<ResponseResult<LKTeacherLevelDto>> Handle(CreateLKTeacherLevelCommand request, CancellationToken cancellationToken)
        {


            var entity = _mapper.Map<LKTeacherLevel>(request.Dto);


            await _unitOfWork.LKRepository<LKTeacherLevel>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetLKTeacherLevelByIdQuery { Id = entity.Id });

            return ResponseResult<LKTeacherLevelDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
