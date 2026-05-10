
namespace GradeX.Application.Features.Students.Commands.Delete
{
    public class DeleteStudentHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteStudentCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Domain.Entities.Students.Student>().GetByIdAsync(request.Id);

                if (entity == null)
                    return ResponseResult<Guid>.Error("NOT_FOUND");

                await _unitOfWork.Repository<Domain.Entities.Students.Student>().DeleteAsync(entity);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
            }catch(Exception ex)
            {
                throw ex;
            }
        }
    }

}
