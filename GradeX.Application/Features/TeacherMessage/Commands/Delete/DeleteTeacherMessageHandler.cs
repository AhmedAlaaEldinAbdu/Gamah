
using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.TeacherMessages.Commands.Delete
{
    public class DeleteTeacherMessageHandler(IUnitOfWork _unitOfWork) : IRequestHandler<DeleteTeacherMessageCommand, TeacherResponseResult<Guid>>
    {


        public async Task<TeacherResponseResult<Guid>> Handle(DeleteTeacherMessageCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Message>().GetByIdAsync(request.Id);

            if (entity == null)
                throw new  NotFoundException("NOT_FOUND");

            await _unitOfWork.Repository<Message>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<Guid>.Success(request.Id, "DELETED_SUCCESSFULLY");
        }
    }

}
