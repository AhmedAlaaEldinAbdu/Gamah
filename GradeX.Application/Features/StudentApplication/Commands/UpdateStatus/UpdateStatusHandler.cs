

using GradeX.Application.Features.StudentApplications.Queries.GetById;

namespace GradeX.Application.Features.StudentApplication.Commands.UpdateStatus
{
    public class UpdateStatusHandler(IUnitOfWork _unitOfWork ,IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateStatusCommand, ResponseResult<StudentApplicationDto>>
    {
        public async Task<ResponseResult<StudentApplicationDto>> Handle(UpdateStatusCommand request, CancellationToken cancellationToken)
        {
            var entity =  _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>()
                .GetAllAsNoTracking(x=> x.Id == request.Id).
                FirstOrDefault();

            if (entity == null)
                return ResponseResult<StudentApplicationDto>.Error(_localizer["NOT_FOUND"]);

            entity.Status = request.Status;

            if(request.Status == StudentApplicationStatus.Accept)
            {
                var student = await _unitOfWork.Repository<Domain.Entities.Students.Student>().GetByIdAsync(entity.StudentId);
                if(student != null)
                {
                    student.SchoolBrancheId = entity.SchoolBrancheId;
                    await _unitOfWork.Repository<Domain.Entities.Students.Student>().UpdateAsync(student);
                }

            }

            await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentApplicationByIdQuery { Id = entity.Id });

            return ResponseResult<StudentApplicationDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}
