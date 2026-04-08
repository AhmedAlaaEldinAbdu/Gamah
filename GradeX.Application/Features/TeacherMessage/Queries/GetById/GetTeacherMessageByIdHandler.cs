namespace GradeX.Application.Features.TeacherMessages.Queries.GetById
{
    public class GetTeacherMessageByIdHandler(
        IUnitOfWork _unitOfWork, ICurrentLanguage currentLanguage, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetTeacherMessageByIdQuery, TeacherResponseResult<TeacherMessageDto>>
    {
        public async Task<TeacherResponseResult<TeacherMessageDto>> Handle(GetTeacherMessageByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var lang = currentLanguage.Language;

                var entity = await _unitOfWork.Repository<Message>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new TeacherMessageDto
                            {
                                Id = x.Id,
                                SchoolBranchesId = x.SchoolBranchesId,
                                SchoolName = lang.Localize(x.SchoolBranches.School.NameAr, x.SchoolBranches.School.NameAr),
                                ClassroomId = x.ClassroomId,
                                ClassroomName = lang.Localize(x.Classroom.Name, x.Classroom.NameEn),
                                GradeId = x.GradeId,
                                GradeName = lang.Localize(x.Grade.NameAr, x.Grade.NameEn),
                                message = x.message,
                                SendType = x.SendType,
                                TeacherId = x.TeacherId,
                                MessageStudents = x.MessageStudents.Select(x => new MessageStudentsDto
                                {
                                    Id = x.StudentId,
                                    Name = x.Student.FirstName + " " + x.Student.SecondName + " " + x.Student.ThirdName + " " + x.Student.FourthName
                                }).ToList(),
                                MessageAtachments = x.MessageAtachments.Select(x => new MessageAtachmentsDto
                                {
                                    Id = x.Id,
                                    FileName = x.fileName,
                                    FilePath = x.fileUrl
                                }).ToList(),


                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return TeacherResponseResult<TeacherMessageDto>.Success(null, _localizer["RETRIEVED_SUCCESSFULLY"]);


                return TeacherResponseResult<TeacherMessageDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}