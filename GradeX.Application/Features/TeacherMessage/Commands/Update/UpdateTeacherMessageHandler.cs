using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.TeacherMessages.Queries.GetById;

namespace GradeX.Application.Features.TeacherMessages.Commands.Update
{
    public class UpdateTeacherMessageHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<UpdateTeacherMessageCommand, TeacherResponseResult<TeacherMessageDto>>
    {


        public async Task<TeacherResponseResult<TeacherMessageDto>> Handle(UpdateTeacherMessageCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Message>().GetByIdAsync(request.Id);

            if (entity == null)
               throw new NotFoundException("NOT_FOUND");



            await _unitOfWork.Repository<Message>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetTeacherMessageByIdQuery { Id = entity.Id });

            return TeacherResponseResult<TeacherMessageDto>.Success(dto.Data, "UPDATED_SUCCESSFULLY");

        }
    }

}