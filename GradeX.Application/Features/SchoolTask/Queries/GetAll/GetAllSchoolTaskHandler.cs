
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.SchoolTasks.Queries.GetAll
{
    public class GetAllSchoolTaskHandler(UserManager<ApplicationUser> userManager,IUnitOfWork _unitOfWork) : IRequestHandler<GetAllSchoolTasksQuery, ResponseResult<GetAllSchoolTaskDto>>
    {


        public async Task<ResponseResult<GetAllSchoolTaskDto>> Handle(GetAllSchoolTasksQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var lang = request.Language?.ToLower() ?? "ar";


            var items = _unitOfWork.Repository<SchoolTask>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select( x => new SchoolTaskDto
                      {
                          Id = x.Id,
                          Name= lang == "en" ? x.NameEn : x.NameAr,
                          AssignmentType= x.AssignmentType,
                          StartPageNumber= x.StartPageNumber,
                          LKSchoolStageId= x.LKSchoolStageId,
                          LKSchoolStageName= lang == "en" ? x.LKSchoolStage.EnglishName : x.LKSchoolStage.ArabicName,
                          ClassroomId= x.ClassroomId,
                          ClassroomName= lang == "en" ? x.Classroom.NameEn : x.Classroom.Name,
                          Date= x.Date,
                          DeliveryDate= x.DeliveryDate,
                          Description= lang == "en" ? x.DescriptionEn : x.DescriptionAr,
                          EndPageNumber= x.EndPageNumber,
                          MaterialId= x.MaterialId,
                          MaterialName= lang == "en" ? x.Material.NameEn : x.Material.Name,
                          TaskType= x.TaskType,
                          AttachmentUrls=x.Attachments.Select(a=>a.FileUrl).ToList(),
                          TeatcherName= "await userManager.Users.FirstOrDefaultAsync(u => u.Id == x.CreatedById.ToString()).Result.FullName,"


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