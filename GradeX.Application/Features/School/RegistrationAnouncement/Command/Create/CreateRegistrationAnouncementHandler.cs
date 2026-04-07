using GradeX.Application.Features.School.RegistrationAnouncement.Query.GetById;

namespace GradeX.Application.Features.School.RegistrationAnouncement.Command.Create
{
    public class CreateRegistrationAnouncementHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _localizer, IMediator _mediator)
        : IRequestHandler<CreateRegistrationAnouncementCommand, ResponseResult<RegistrationAnouncementDto>>
    {
        public async Task<ResponseResult<RegistrationAnouncementDto>> Handle(
            CreateRegistrationAnouncementCommand request,
            CancellationToken cancellationToken)
        {
            var dto = request.Dto;

            var grades = _unitOfWork.Repository<Grade>()
                .GetAllAsNoTracking(g => dto.GradeIds.Contains(g.Id))
                .ToList();

            var entity = new Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncement
            {
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                RegistrationAnouncementStatus = RegistrationAnouncementStatus.Valid,
                //Grades = grades
            };

            await _unitOfWork.Repository<Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncement>()
                .AddAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(
                new GetRegistrationAnouncementByIdQuery { Id = entity.Id },
                cancellationToken);

            return Ardalis.Result.Result.Success(result, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}