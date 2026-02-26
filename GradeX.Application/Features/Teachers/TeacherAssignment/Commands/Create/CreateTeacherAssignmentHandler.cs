using GradeX.Application.Features.TeacherAssignments.Queries.GetById;

namespace GradeX.Application.Features.TeacherAssignments.Commands.Create

{
    public class CreateTeacherAssignmentHandler(IUnitOfWork _unitOfWork, IMapper _mapper, 
        IMediator _mediator, IStringLocalizer<SharedResource> _localizer) : 
        IRequestHandler<CreateTeacherAssignmentCommand, ResponseResult<TeacherAssignmentDto>>
    {
        public async Task<ResponseResult<TeacherAssignmentDto>> Handle(CreateTeacherAssignmentCommand request, CancellationToken cancellationToken)
        {
            var entity = new TeacherAssignment
            {
                SchoolBranchesId=request.Dto.SchoolBranchesId,
                TeacherId = request.Dto.TeacherId,
                GradeId = request.Dto.GradeId,
                MaterialId= request.Dto.MaterialId,
                Classrooms = request.Dto.ClassroomIds.Select(id => new TeacherAssignmentClassroom
                {
                    ClassroomId = id
                }).ToList(),

                Books = request.Dto.BookIds.Select(id => new TeacherAssignmentBook
                {
                    BookId = id
                }).ToList()
            };
            entity.Teacher.SchoolBrancheId = request.Dto.SchoolBranchesId;

            await _unitOfWork.Repository<TeacherAssignment>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetTeacherAssignmentByIdQuery { Id = entity.Id });

            return ResponseResult<TeacherAssignmentDto>.Success(dto.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
