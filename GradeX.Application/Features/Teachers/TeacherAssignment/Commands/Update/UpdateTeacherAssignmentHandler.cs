using GradeX.Application.Features.TeacherAssignments.Queries.GetById;

namespace GradeX.Application.Features.TeacherAssignments.Commands.Update
{
    public class UpdateTeacherAssignmentHandler(IUnitOfWork _unitOfWork, IMapper _mapper,
        IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateTeacherAssignmentCommand, ResponseResult<TeacherAssignmentDto>>
    {
        public async Task<ResponseResult<TeacherAssignmentDto>> Handle(UpdateTeacherAssignmentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<TeacherAssignment>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<TeacherAssignmentDto>.Error(_localizer["NOT_FOUND"]);



            // 2) Update simple fields
            entity.TeacherId = request.Dto.TeacherId;
            entity.GradeId = request.Dto.GradeId;
            entity.MaterialId = request.Dto.MaterialId;
            entity.SchoolBranchesId= request.Dto.SchoolBranchesId;

            // ===============================
            // 3) Update Classrooms
            // ===============================
            entity.Classrooms.Clear(); // remove old

            entity.Classrooms = request.Dto.ClassroomIds.Select(id => new TeacherAssignmentClassroom
            {
                ClassroomId = id,
                TeacherAssignmentId = entity.Id
            }).ToList();

            // ===============================
            // 4) Update Books
            // ===============================
            entity.Books.Clear(); // remove old

            entity.Books = request.Dto.BookIds.Select(id => new TeacherAssignmentBook
            {
                BookId = id,
                TeacherAssignmentId = entity.Id
            }).ToList();
            await _unitOfWork.Repository<TeacherAssignment>().UpdateAsync(entity);


            // 5) Save
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            // return updated DTO
            var dto = await _mediator.Send(new GetTeacherAssignmentByIdQuery { Id = entity.Id });

            return ResponseResult<TeacherAssignmentDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}
