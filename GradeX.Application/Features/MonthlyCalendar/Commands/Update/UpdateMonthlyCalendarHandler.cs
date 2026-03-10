using GradeX.Application.Features.MonthlyCalendars.Queries.GetById;

namespace GradeX.Application.Features.MonthlyCalendars.Commands.Update
{
    public class UpdateMonthlyCalendarHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateMonthlyCalendarCommand, ResponseResult<MonthlyCalendarDto>>
    {


        public async Task<ResponseResult<MonthlyCalendarDto>> Handle(UpdateMonthlyCalendarCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<MonthlyCalendar>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<MonthlyCalendarDto>.Error(_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);

            await _unitOfWork.Repository<MonthlyCalendarClass>()
                               .DeleteRangeAsync(entity.MonthlyCalendarClass);

            await _unitOfWork.Repository<MonthlyCalendarGrade>()
                               .DeleteRangeAsync(entity.MonthlyCalendarGrade);
            if (request.Dto.Grades?.Any() == true)
            {
                entity.MonthlyCalendarGrade = request.Dto.Grades
                    .Select(g => new MonthlyCalendarGrade
                    {
                        GradeId = g
                    }).ToList();
            }

            if (request.Dto.ClassRomms?.Any() == true)
            {
                entity.MonthlyCalendarClass = request.Dto.ClassRomms
                    .Select(c => new MonthlyCalendarClass
                    {
                        ClassroomId = c
                    }).ToList();
            }


            await _unitOfWork.Repository<MonthlyCalendar>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetMonthlyCalendarByIdQuery { Id = entity.Id });

            return ResponseResult<MonthlyCalendarDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}