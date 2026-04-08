
namespace GradeX.Application.Features.TeacherAssignments.Commands.Delete
{
    public class DeleteTeacherAssignmentHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _loaclizer)
        : IRequestHandler<DeleteTeacherAssignmentCommand, ResponseResult<Guid>>
    {


        public async Task<ResponseResult<Guid>> Handle(DeleteTeacherAssignmentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<TeacherAssignment>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<Guid>.Error(_loaclizer["NOT_FOUND"]);

            await _unitOfWork.Repository<TeacherAssignment>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(request.Id, _loaclizer["DELETED_SUCCESSFULLY"]);
        }
    }

}
