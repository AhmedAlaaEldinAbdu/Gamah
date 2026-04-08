using GradeX.Application.Features.MonthlyCalendars.Queries.GetById;

namespace GradeX.Application.Features.MonthlyCalendars.Commands.Create

{
    public class CreateMonthlyCalendarHandler(
        IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateMonthlyCalendarCommand, ResponseResult<MonthlyCalendarDto>>
    {


        public async Task<ResponseResult<MonthlyCalendarDto>> Handle(CreateMonthlyCalendarCommand request, CancellationToken cancellationToken)
        {


            var entity = _mapper.Map<MonthlyCalendar>(request.Dto);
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

            await _unitOfWork.Repository<MonthlyCalendar>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetMonthlyCalendarByIdQuery { Id = entity.Id });

            return ResponseResult<MonthlyCalendarDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
