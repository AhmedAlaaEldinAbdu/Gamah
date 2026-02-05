using GradeX.Application.Features.Students.Queries.GetById;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Student.AssignToClassroom
{
    public class AssignToClassroomHandler(IWebHostEnvironment _hosting, IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<AssignToClassroomCommand, ResponseResult<string>>
    {


        public async Task<ResponseResult<string>> Handle(AssignToClassroomCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.Students.Student>().GetAllAsNoTracking(x=>x.Id==request.StudentId).FirstOrDefault();

            if (entity==null)
                return ResponseResult<string>.Error("NOT_FOUND");

            entity.ClassroomId = request.Classrommid;
            
            
            await _unitOfWork.Repository<Domain.Entities.Students.Student>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentByIdQuery { Id = entity.Id });

            return ResponseResult<string>.Success(null, "ADDED_SUCCESSFULY");
        }
    }

}
