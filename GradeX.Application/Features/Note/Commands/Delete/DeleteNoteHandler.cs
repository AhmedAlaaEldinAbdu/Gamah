
namespace GradeX.Application.Features.Notes.Commands.Delete
{
    public class DeleteNoteHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteNoteCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteNoteCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Note>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error("NOT_FOUND");

            await _unitOfWork.Repository<Note>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
