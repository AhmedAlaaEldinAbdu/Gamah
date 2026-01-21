
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.SchoolTasks.Queries.GetAll
{
    public class GetAllTaskByStudentIdHandler(UserManager<ApplicationUser> userManager,IUnitOfWork _unitOfWork) : IRequestHandler<GetAllTaskByStudentIdQuery, ResponseResult<GetAllTaskByStudentIdDto>>
    {


        public async Task<ResponseResult<GetAllTaskByStudentIdDto>> Handle(GetAllTaskByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var lang = request.Language?.ToLower() ?? "ar";


            var items = _unitOfWork.Repository<TaskStudent>()
                        .GetAllAsTracking(x =>
                          
                             x.StudentId == request.StudentId &&
                            (!request.Date.HasValue ||
                             x.SchoolTask.Date.Date == request.Date.Value.Date) &&

                            // Submission Status
                            (!request.SubmissionStatus.HasValue ||
                             x.SubmissionStatus == request.SubmissionStatus)&&

                            (!request.MaterialId.HasValue || x.SchoolTask.MaterialId == request.MaterialId) &&
                            (!request.TaskType.HasValue || x.SchoolTask.TaskType == request.TaskType
                            ),
                            request.PageIndex,
                            request.PageSize,
                            ref pagination).Select(x => new GetTaskByStudentIdDto
                            {
                                Id = x.SchoolTask.Id,
                                Name = lang == "en" ? x.SchoolTask.NameEn : x.SchoolTask.NameAr,
                                AssignmentType = x.SchoolTask.AssignmentType,
                                StartPageNumber = x.SchoolTask.StartPageNumber,
                                LKSchoolStageId = x.SchoolTask.LKSchoolStageId,
                                LKSchoolStageName = lang == "en" ? x.SchoolTask.LKSchoolStage.EnglishName : x.SchoolTask.LKSchoolStage.ArabicName,
                                ClassroomId = x.SchoolTask.ClassroomId,
                                ClassroomName = lang == "en" ? x.SchoolTask.Classroom.NameEn : x.SchoolTask.Classroom.Name,
                                Date = x.SchoolTask.Date,
                                DeliveryDate = x.SchoolTask.DeliveryDate,
                                Description = lang == "en" ? x.SchoolTask.DescriptionEn : x.SchoolTask.DescriptionAr,
                                EndPageNumber = x.SchoolTask.EndPageNumber,
                                MaterialId = x.SchoolTask.MaterialId,
                                MaterialName = lang == "en" ? x.SchoolTask.Material.NameEn : x.SchoolTask.Material.Name,
                                TaskType = x.SchoolTask.TaskType,
                                AttachmentUrls = x.Attachments.Select(a => a.FileUrl).ToList(),
                                SchoolBranchesId = x.SchoolTask.SchoolBranchesId,
                                TeatcherName = userManager.Users.FirstOrDefault(u => u.Id == x.SchoolTask.CreatedById.ToString()).FullName ?? "",
                                StudentId=x.StudentId,
                                SubmissionStatus = x.SubmissionStatus,
                                TaskStudentId=x.Id,
                                StudentName= x.Student.FirstName + " " + x.Student.SecondName + " " + x.Student.ThirdName + " " + x.Student.FourthName,
                                

                            })
                        .ToList();


            if (!items.Any())
                return ResponseResult<GetAllTaskByStudentIdDto>.Error("NOT_FOUND");


            var response = new GetAllTaskByStudentIdDto
            {
                GetTaskStatusDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllTaskByStudentIdDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}