
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.SchoolTasks.Queries.GetById
{
    public class GetSchoolTaskByIdHandler(UserManager<ApplicationUser> userManager, IUnitOfWork _unitOfWork) : IRequestHandler<GetSchoolTaskByIdQuery, ResponseResult<SchoolTaskDto>>
    {


        public async Task<ResponseResult<SchoolTaskDto>> Handle(GetSchoolTaskByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var lang = request.Language?.ToLower() ?? "ar";

                var entity = await _unitOfWork.Repository<Domain.Entities.Tasks.SchoolTask>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new SchoolTaskDto
                            {
                                Id = x.Id,
                                Name = lang == "en" ? x.NameEn : x.NameAr,
                                AssignmentType = x.AssignmentType,
                                StartPageNumber = x.StartPageNumber,
                                LKSchoolStageId = x.LKSchoolStageId,
                                LKSchoolStageName = lang == "en" ? x.LKSchoolStage.EnglishName : x.LKSchoolStage.ArabicName,
                                ClassroomId = x.ClassroomId,
                                ClassroomName = lang == "en" ? x.Classroom.NameEn : x.Classroom.Name,
                                Date = x.Date,
                                DeliveryDate = x.DeliveryDate,
                                Description = lang == "en" ? x.DescriptionEn : x.DescriptionAr,
                                EndPageNumber = x.EndPageNumber,
                                MaterialId = x.MaterialId,
                                MaterialName = lang == "en" ? x.Material.NameEn : x.Material.Name,
                                TaskType = x.TaskType,
                                AttachmentUrls = x.Attachments.Select(a => a.FileUrl).ToList(),
                                SchoolBranchesId = x.SchoolBranchesId,
                                TeatcherName = userManager.Users.FirstOrDefault(u => u.Id == x.CreatedById.ToString()).FullName ?? "",
                                TotalTaskNumber = x.TaskStudents.Count(),
                                CorrectTaskNumber = x.TaskStudents.Count(x => x.SubmissionStatus == SubmissionStatus.Corrected)

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<SchoolTaskDto>.Error("NOT_FOUND");


                return ResponseResult<SchoolTaskDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}