using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.TeacherNotes.Queries.GetById;

namespace GradeX.Application.Features.TeacherNotes.Commands.Update
{
    public class UpdateTeacherNoteHandler(
        IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateTeacherNoteCommand, TeacherResponseResult<TeacherNoteDto>>
    {


        public async Task<TeacherResponseResult<TeacherNoteDto>> Handle(UpdateTeacherNoteCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Note>().GetByIdAsync(request.Id);

            if (entity == null)
               throw new NotFoundException (_localizer["NOT_FOUND"]);

            _mapper.Map(request.Dto, entity);


            await _unitOfWork.Repository<Note>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetTeacherNoteByIdQuery { Id = entity.Id });

            return TeacherResponseResult<TeacherNoteDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}