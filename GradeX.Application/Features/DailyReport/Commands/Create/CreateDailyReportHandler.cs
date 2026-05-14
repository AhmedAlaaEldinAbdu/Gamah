using GradeX.Application.Features.DailyReports.Queries.GetById;

namespace GradeX.Application.Features.DailyReports.Commands.Create

{
    public class CreateDailyReportHandler(IUnitOfWork _unitOfWork, IMediator _mediator,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateDailyReportCommand, TeacherResponseResult<DailyReportDto>>
    {
        public async Task<TeacherResponseResult<DailyReportDto>> Handle(CreateDailyReportCommand request, CancellationToken cancellationToken)
        {
            List<Guid> studentIds;

            if (request.AssignmentType == AssignmentType.AllStudents)
            {
                studentIds = await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                    .GetAllAsNoTracking(s => s.ClassroomId == request.ClassroomId)
                    .Select(s => s.Id)
                    .ToListAsync(cancellationToken);
            }
            else
            {
                studentIds = request.StudentIds;
            }
            // Generate Report Number => #00001
            var reportsCount = await _unitOfWork
                .Repository<Domain.Entities.DailyReports.DailyReport>()
                .GetAllAsNoTracking(x=> !x.IsDeleted)
                .CountAsync(cancellationToken);

            var reportNumber = $"#{(reportsCount + 1):D5}";

            var entity = new Domain.Entities.DailyReports.DailyReport
            {
                ReportNumber = reportNumber,
                ClassroomId = request.ClassroomId,
                GradeId = request.GradeId,
                TeacherId = request.TeacherId,
                AcademicLevel = request.AcademicLevel,
                AssignmentType = request.AssignmentType,
                BehaviorLevel = request.BehaviorLevel,
                HealthLevel = request.HealthLevel,
                DailyReportStudents = studentIds
                    .Select(studentId => new DailyReportStudent
                    {
                        StudentId = studentId
                    })
                    .ToList()


            };


            await _unitOfWork.Repository<Domain.Entities.DailyReports.DailyReport>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetDailyReportByIdQuery { Id = entity.Id });

            return TeacherResponseResult<DailyReportDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }

}
