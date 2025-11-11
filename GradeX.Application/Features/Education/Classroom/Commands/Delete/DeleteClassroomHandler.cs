
namespace GradeX.Application.Features.Classrooms.Commands.Delete
{
    public class DeleteClassroomHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteClassroomCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteClassroomCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Classroom>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            await _unitOfWork.Repository<Classroom>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
