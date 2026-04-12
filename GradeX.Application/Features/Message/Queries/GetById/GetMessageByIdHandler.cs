
namespace GradeX.Application.Features.Messages.Queries.GetById
{
    public class GetMessageByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetMessageByIdQuery, ResponseResult<MessageDto>>
    {


        public async Task<ResponseResult<MessageDto>> Handle(GetMessageByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Message>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new MessageDto
                            {
                                Id = x.Id,
                                SchoolBranchesId = x.SchoolBranchesId,
                                StudentId= x.StudentId,
                                StudentName=x.Student.FirstName+" "+ x.Student.SecondName + " " + x.Student.ThirdName + " " + x.Student.FourthName,
                                StudentPicture = x.Student.ProfilePicture,
                                message = x.message,
                                Teachers=x.MessageTeachers.Select(t=> new MessageTeacherDto
                                {
                                    Id=t.TeacherId,
                                    Name=t.Teacher.User.FullName,
                                                                        
                                }).ToList(),
                                Atachments=x.MessageAtachments.Select(a=> new MessageAttachmentDto
                                {
                                    Id=a.Id,
                                    FileName=a.fileName,
                                    FileUrl=a.fileUrl,

                                }).ToList()


                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<MessageDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<MessageDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}