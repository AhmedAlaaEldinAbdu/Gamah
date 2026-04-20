
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.SchoolTasks.Queries.GetAll
{
    public class GetAllSchoolTaskHandler(
        UserManager<ApplicationUser> userManager,IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage)
        : IRequestHandler<GetAllSchoolTasksQuery, ResponseResult<GetAllSchoolTaskDto>>
    {


        public async Task<ResponseResult<GetAllSchoolTaskDto>> Handle(GetAllSchoolTasksQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var lang = _currentLanguage.Language;


            var items = _unitOfWork.Repository<Domain.Entities.Tasks.SchoolTask>()
                        .GetAllAsTracking(x =>
                            (!request.SchoolBranchesId.HasValue || x.SchoolBranchesId == request.SchoolBranchesId) &&
                            (!request.ClassroomId.HasValue || x.ClassroomId == request.ClassroomId) &&

                            (string.IsNullOrEmpty(request.Name) ||
                                x.NameAr.Contains(request.Name) ||
                                x.NameEn.Contains(request.Name)) &&
                            (!request.MaterialId.HasValue || x.MaterialId == request.MaterialId) &&
                            (!request.TaskType.HasValue || x.TaskType == request.TaskType),
                            request.PageIndex,
                            request.PageSize,
                            ref pagination).Select( x => new SchoolTaskDto
                      {
                          Id = x.Id,
                          Name= lang.Localize(x.NameAr ?? "", x.NameEn ?? ""),
                          AssignmentType= x.AssignmentType,
                          StartPageNumber= x.StartPageNumber,
                          GradeId= x.GradeId,
                          GradeName= lang.Localize(x.Grade.NameAr ?? "", x.Grade.NameEn ?? ""),
                          ClassroomId= x.ClassroomId,
                          ClassroomName= lang.Localize(x.Classroom.Name ?? "", x.Classroom.NameEn ?? ""),
                          Date= x.Date,
                          DeliveryDate= x.DeliveryDate,
                          Description= lang.Localize(x.DescriptionAr ?? "", x.DescriptionEn ?? ""),
                          EndPageNumber= x.EndPageNumber,
                          MaterialId= x.MaterialId,
                          MaterialName= lang.Localize(x.Material.Name ?? "", x.Material.NameEn ?? ""),
                          TaskType= x.TaskType,
                          AttachmentUrls=x.Attachments.Select(a=>a.FileUrl).ToList(),
                          SchoolBranchesId=x.SchoolBranchesId,
                                 TeacherId = x.CreatedById,
                                TeatcherName =  userManager.Users.FirstOrDefault(u => u.Id == x.CreatedById.ToString()).FullName??"",
                          TotalTaskNumber=x.TaskStudents.Count(),
                          CorrectTaskNumber=x.TaskStudents.Count(x=>x.SubmissionStatus== SubmissionStatus.Corrected)

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllSchoolTaskDto>.Error("NOT_FOUND");


            var response = new GetAllSchoolTaskDto
            {
                SchoolTaskDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllSchoolTaskDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}