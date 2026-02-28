using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.DailyReports.Queries.GetById;

namespace GradeX.Application.Features.DailyReports.Commands.Update
{
    public class UpdateDailyReportHandler(IUnitOfWork _unitOfWork, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateDailyReportCommand, TeacherResponseResult<DailyReportDto>>
    {
        public async Task<TeacherResponseResult<DailyReportDto>> Handle(UpdateDailyReportCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.DailyReports.DailyReport>().GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);

            entity.ClassroomId = request.ClassroomId;
            entity.GradeId = request.GradeId;
            entity.TeacherId = request.TeacherId;
            entity.AcademicLevel = request.AcademicLevel;
            entity.AssignmentType = request.AssignmentType;
            entity.BehaviorLevel = request.BehaviorLevel;
            entity.HealthLevel = request.HealthLevel;

            await _unitOfWork.Repository<DailyReportStudent>()
          .DeleteRangeAsync(entity.DailyReportStudents);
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
            entity.DailyReportStudents = studentIds
                    .Select(studentId => new DailyReportStudent
                    {
                        StudentId = studentId
                    })
                    .ToList();


            await _unitOfWork.Repository<Domain.Entities.DailyReports.DailyReport>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetDailyReportByIdQuery { Id = entity.Id });

            return TeacherResponseResult<DailyReportDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}