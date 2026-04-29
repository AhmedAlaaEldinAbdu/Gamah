
using GradeX.Application.Common.Response.Exceptions;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.SchoolTasks.Queries.GetById
{
    public class GetSchoolTaskByIdTeacherHandler(IStringLocalizer<SharedResource> _localizer,
        UserManager<ApplicationUser> userManager, IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage)
        : IRequestHandler<GetSchoolTaskByIdTeacherQuery, TeacherResponseResult<SchoolTaskDto>>
    {


        public async Task<TeacherResponseResult<SchoolTaskDto>> Handle(GetSchoolTaskByIdTeacherQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var lang = _currentLanguage.Language;

                var entity = await _unitOfWork.Repository<Domain.Entities.Tasks.SchoolTask>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new SchoolTaskDto
                            {
                                Id = x.Id,
                                Name = lang.Localize(x.NameAr ?? "", x.NameEn ?? ""),
                                AssignmentType = x.AssignmentType,
                                StartPageNumber = x.StartPageNumber,
                                GradeId = x.GradeId,
                                GradeName = lang.Localize(x.Grade.NameAr ?? "", x.Grade.NameEn ?? ""),
                                ClassroomId = x.ClassroomId,
                                ClassroomName = lang.Localize(x.Classroom.Name ?? "", x.Classroom.NameEn ?? ""),
                                Date = x.Date,
                                DeliveryDate = x.DeliveryDate,
                                Description = lang.Localize(x.DescriptionAr ?? "", x.DescriptionEn ?? ""),
                                EndPageNumber = x.EndPageNumber,
                                MaterialId = x.MaterialId,
                                MaterialName = lang.Localize(x.Material.Name ?? "", x.Material.NameEn ?? ""),
                                TaskType = x.TaskType,
                                AttachmentUrls = x.Attachments.Select(a => a.FileUrl).ToList(),
                                SchoolBranchesId = x.SchoolBranchesId,
                                TeacherId = x.CreatedById,
                                TeatcherName = userManager.Users.FirstOrDefault(u => u.Id == x.CreatedById.ToString()).FullName ?? "",
                                TotalTaskNumber = x.TaskStudents.Count(),
                                CorrectTaskNumber = x.TaskStudents.Count(x => x.SubmissionStatus == SubmissionStatus.Corrected)

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    throw new NotFoundException(_localizer["NOT_FOUND"]);


                return TeacherResponseResult<SchoolTaskDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}