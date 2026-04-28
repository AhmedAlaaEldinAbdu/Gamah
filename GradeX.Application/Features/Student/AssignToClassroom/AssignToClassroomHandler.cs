using GradeX.Application.Features.Students.Queries.GetById;

namespace GradeX.Application.Features.Student.AssignToClassroom
{
    public class AssignToClassroomHandler(IUnitOfWork _unitOfWork, IMediator _mediator)
        : IRequestHandler<AssignToClassroomCommand, ResponseResult<string>>
    {
        public async Task<ResponseResult<string>> Handle(AssignToClassroomCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.Students.Student>().GetAllAsNoTracking(x => x.Id == request.StudentId).FirstOrDefault();

            if (entity == null)
                return ResponseResult<string>.Error("NOT_FOUND");
            var Classroom = _unitOfWork.Repository<Domain.Entities.Education.Classroom>().GetAllAsNoTracking(x => x.Id == request.Classrommid).FirstOrDefault();


            entity.ClassroomId = request.Classrommid;
            entity.GradeId = Classroom?.GradeId;


            await _unitOfWork.Repository<Domain.Entities.Students.Student>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentByIdQuery { Id = entity.Id });

            return ResponseResult<string>.Success(null, "ADDED_SUCCESSFULY");
        }
    }

}
