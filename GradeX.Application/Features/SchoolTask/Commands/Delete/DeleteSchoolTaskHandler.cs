
namespace GradeX.Application.Features.SchoolTasks.Commands.Delete
{
    public class DeleteSchoolTaskHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteSchoolTaskCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteSchoolTaskCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Tasks.SchoolTask>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            await _unitOfWork.Repository<Domain.Entities.Tasks.SchoolTask>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
