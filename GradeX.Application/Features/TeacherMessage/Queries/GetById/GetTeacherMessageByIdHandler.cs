
using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.TeacherMessages.Queries.GetById
{
    public class GetTeacherMessageByIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetTeacherMessageByIdQuery, TeacherResponseResult<TeacherMessageDto>>
    {


        public async Task<TeacherResponseResult<TeacherMessageDto>> Handle(GetTeacherMessageByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Message>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new TeacherMessageDto
                            {
                                Id = x.Id,

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                   throw new  NotFoundException ("NOT_FOUND");


                return TeacherResponseResult<TeacherMessageDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}