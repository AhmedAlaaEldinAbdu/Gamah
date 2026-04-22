using GradeX.Application.Features.StudentApplications.Queries.GetById;

namespace GradeX.Application.Features.StudentApplications.Commands.EditRequest
{
    public class EditRequestHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, IMediator _mediator) : IRequestHandler<EditRequestCommand, ResponseResult<StudentApplicationDto>>
    {
        public async Task<ResponseResult<StudentApplicationDto>> Handle(EditRequestCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>()
                .GetAllAsTracking(s => s.Id == request.StudentApplication && s.Status == StudentApplicationStatus.Pending)
                .FirstOrDefaultAsync(cancellationToken);

            if (entity == null)
                return ResponseResult<StudentApplicationDto>.Error(_localizer["NOT_FOUND"]);

            entity.EditRequest = request.EditRequest;
            entity.Status = StudentApplicationStatus.EditRequest;



            await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentApplicationByIdQuery { Id = entity.Id });

            return ResponseResult<StudentApplicationDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }
}