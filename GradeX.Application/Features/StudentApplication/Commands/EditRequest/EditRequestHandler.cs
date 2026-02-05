using GradeX.Application.Features.StudentApplications.Commands.Update;
using GradeX.Application.Features.StudentApplications.Queries.GetById;

namespace GradeX.Application.Features.StudentApplications.Commands.EditRequest
{
    public class EditRequestHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<EditRequestCommand, ResponseResult<StudentApplicationDto>>
    {


        public async Task<ResponseResult<StudentApplicationDto>> Handle(EditRequestCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>().GetByIdAsync(request.StudentApplication);

            if (entity == null)
                return ResponseResult<StudentApplicationDto>.Error("NOT_FOUND");

            entity.EditRequest = request.EditRequest;
            entity.Status = StudentApplicationStatus.EditRequest;
 ;




            await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentApplicationByIdQuery { Id = entity.Id });

            return ResponseResult<StudentApplicationDto>.Success(dto.Data, "UPDATED_SUCCESSFULLY");

        }
    }

}