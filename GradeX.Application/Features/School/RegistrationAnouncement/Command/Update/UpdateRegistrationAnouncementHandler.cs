using GradeX.Application.Features.School.RegistrationAnouncement.Query.GetById;

namespace GradeX.Application.Features.School.RegistrationAnouncement.Command.Update
{
    public class UpdateRegistrationAnouncementHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _localizer, IMediator _mediator)
        : IRequestHandler<UpdateRegistrationAnouncementCommand, ResponseResult<RegistrationAnouncementDto>>
    {
        public async Task<ResponseResult<RegistrationAnouncementDto>> Handle(
     UpdateRegistrationAnouncementCommand request,
     CancellationToken cancellationToken)
        {
            var dto = request.Dto;

            var entity = await _unitOfWork.Repository<Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncement>()
                .GetAllAsTracking(x => x.Id == dto.Id)
             //   .Include(x => x.Grades)
                .FirstOrDefaultAsync(cancellationToken);

            if (entity == null)
                return ResponseResult<RegistrationAnouncementDto>.Error(_localizer["NOT_FOUND"]);

            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.RegistrationAnouncementStatus = RegistrationAnouncementStatus.Valid;

            //var currentGradeIds = entity.Grades.Select(g => g.Id).ToList();

            //var newGradeIds = dto.GradeIds.Distinct().ToList();

            //var gradesToRemove = entity.Grades
            //    .Where(g => !newGradeIds.Contains(g.Id))
            //    .ToList();

            //foreach (var grade in gradesToRemove)
            //{
            //    await _unitOfWork.Repository<Domain.Entities.School.RegistrationAnouncement.RegistrationAnouncement>()
            //        .DeleteRangeAsync(x=> x.Grades.Contains(grade));
            //}

            //// ✅ Grades to add (موجودة في request ومش في DB)
            //var gradesToAddIds = newGradeIds
            //    .Where(id => !currentGradeIds.Contains(id))
            //    .ToList();

            //var gradesToAdd = await _unitOfWork.Repository<Grade>()
            //    .GetAllAsNoTracking(g => gradesToAddIds.Contains(g.Id))
            //    .ToListAsync(cancellationToken);

            //foreach (var grade in gradesToAdd)
            //{
            //    entity.Grades.Add(grade);
            //}

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(
                 new GetRegistrationAnouncementByIdQuery { Id = entity.Id },
                 cancellationToken);

            return ResponseResult<RegistrationAnouncementDto>.Success(result.Data, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}
