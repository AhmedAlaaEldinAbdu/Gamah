using GradeX.Application.Features.SystemSettings.Queries.GetById;

namespace GradeX.Application.Features.SystemSettings.Commands.Update
{
    public class UpdateSystemSettingHandler(
        IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateSystemSettingCommand, Ardalis.Result.Result<SystemSettingDto>>
    {


        public async Task<Ardalis.Result.Result<SystemSettingDto>> Handle(UpdateSystemSettingCommand request, CancellationToken cancellationToken)
        {
            var systemsetting = _unitOfWork.Repository<SystemSetting>().GetAllNoTracking().FirstOrDefault();

            if (systemsetting == null)
            {
                systemsetting = _mapper.Map<SystemSetting>(request.Dto);

                await _unitOfWork.Repository<SystemSetting>().AddAsync(systemsetting);

            }
            else
            {
                _mapper.Map(request.Dto, systemsetting);

                await _unitOfWork.Repository<SystemSetting>().UpdateAsync(systemsetting);

            }



            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = _mediator.Send(new GetSystemSettingByIdQuery { Id = systemsetting.Id });

            return Ardalis.Result.Result.Success(dto.Result, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}