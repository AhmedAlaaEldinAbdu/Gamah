
using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.TeacherNotes.Commands.Delete
{
    public class DeleteTeacherNoteHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteTeacherNoteCommand, TeacherResponseResult<Guid>>
    {


        public async Task<TeacherResponseResult<Guid>> Handle(DeleteTeacherNoteCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Note>().GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException ("NOT_FOUND");

            await _unitOfWork.Repository<Note>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
