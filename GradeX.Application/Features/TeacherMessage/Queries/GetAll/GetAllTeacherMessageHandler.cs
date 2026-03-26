
using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.TeacherMessages.Queries.GetAll
{
    public class GetAllTeacherMessageHandler(
        IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage, ICurrentUser currentUser, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllTeacherMessagesQuery, TeacherResponseResult<GetAllTeacherMessageDto>>
    {
        public async Task<TeacherResponseResult<GetAllTeacherMessageDto>> Handle(GetAllTeacherMessagesQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = _currentLanguage.Language;
            var UserId = currentUser.Id.ToString();
            var items = _unitOfWork.Repository<Message>()
                       .GetAllAsTracking(x => x.Teacher.UserId == UserId, request.PageIndex, request.PageSize, ref pagination)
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
                        .ToList();



            if (!items.Any())
                throw new NotFoundException(_localizer["NOT_FOUND"]);


            var response = new GetAllTeacherMessageDto
            {
                TeacherMessageDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return TeacherResponseResult<GetAllTeacherMessageDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}