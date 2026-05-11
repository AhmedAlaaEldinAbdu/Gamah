
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.SchoolTasks.Queries.GetAll
{
    public class GetAllTaskByStudentIdHandler(
        UserManager<ApplicationUser> userManager,IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage)
        : IRequestHandler<GetAllTaskByStudentIdQuery, ResponseResult<GetAllTaskByStudentIdDto>>
    {
        public async Task<ResponseResult<GetAllTaskByStudentIdDto>> Handle(GetAllTaskByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var lang = _currentLanguage.Language;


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
                                Name = lang.Localize(x.SchoolTask.NameAr ?? "", x.SchoolTask.NameEn ?? ""),
                                AssignmentType = x.SchoolTask.AssignmentType,
                                StartPageNumber = x.SchoolTask.StartPageNumber,
                                GradeId = x.SchoolTask.GradeId,
                                GradeName = lang.Localize(x.SchoolTask.Grade.NameAr ?? "", x.SchoolTask.Grade.NameEn ?? ""),
                                ClassroomId = x.SchoolTask.ClassroomId,
                                ClassroomName = lang.Localize(x.SchoolTask.Classroom.Name ?? "", x.SchoolTask.Classroom.NameEn ?? ""),
                                Date = x.SchoolTask.Date,
                                DeliveryDate = x.SchoolTask.DeliveryDate,
                                Description = lang.Localize(x.SchoolTask.DescriptionAr ?? "", x.SchoolTask.DescriptionEn ?? ""),
                                EndPageNumber = x.SchoolTask.EndPageNumber,
                                MaterialId = x.SchoolTask.MaterialId,
                                MaterialName = lang.Localize(x.SchoolTask.Material.Name ?? "", x.SchoolTask.Material.NameEn ?? ""),
                                TaskType = x.SchoolTask.TaskType,
                                AttachmentUrls = x.Attachments.Select(a => a.FileUrl).ToList(),
                                SchoolBranchesId = x.SchoolTask.SchoolBranchesId,
                                TeacherId = x.CreatedById,
                                TeatcherName = userManager.Users.FirstOrDefault(u => u.Id == x.SchoolTask.CreatedById.ToString()).FullName ?? "",
                                StudentId=x.StudentId,
                                SubmissionStatus = x.SubmissionStatus,
                                EvaluationGrade = x.TaskCorrection.EvaluationGrade,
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