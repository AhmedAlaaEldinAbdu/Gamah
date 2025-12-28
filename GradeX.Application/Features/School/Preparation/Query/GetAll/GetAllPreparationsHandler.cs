


using GradeX.Application.Features.School.Preparation.Dto;
using System.Collections.Generic;

namespace GradeX.Application.Features.School.Preparation.Query.GetAll
{
    public class GetAllPreparationsHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllPreparationsQuery, ResponseResult<GetAllPreparationsResponse>>
    {
        public async Task<ResponseResult<GetAllPreparationsResponse>> Handle(GetAllPreparationsQuery request, CancellationToken cancellationToken)
        {

            var pagination = new PaginationResultDto();
            var list = _unitOfWork.Repository<Domain.Entities.School.Preparation>()
                .GetAllAsNoTracking(x => 
                x.SchoolBrancheId == request.SchoolBranchId
                && (request.Request.LKSchoolStageId == null || x.LKSchoolStageId == request.Request.LKSchoolStageId)
                && (string.IsNullOrEmpty(request.Request.Search) || x.TopicAr.Contains(request.Request.Search) || x.TopicAr.Contains(request.Request.Search))
                && (request.Request.ClassRoomId == null || x.PreparationClassRooms.Select(x=> x.ClassRoomId).ToList().Contains(request.Request.ClassRoomId ?? Guid.Empty))
                && (request.Request.Date == null || x.PreparationDate == request.Request.Date)
                 , request.Request.PageIndex , request.Request.PageSize ,ref pagination)
                .Select(x => new PreparationDto()
                {
                    Id = x.Id,
                    PreparationNumber = x.PreparationNumber,
                    BookId = x.BookId,
                    BookName = x.Book.Name,
                    LKSchoolStageId = x.LKSchoolStageId,
                    LKSchoolStageNameAr = x.LKSchoolStage.ArabicName,
                    LKSchoolStageNameEn = x.LKSchoolStage.EnglishName,
                    ContentAr = x.ContentAr,
                    ContentEn = x.ContentEn,
                    FromPage = x.FromPage,
                    MaterialId = x.MaterialId,
                    MaterialNameAr = x.Material.Name,
                    MaterialNameEn = x.Material.NameEn,
                    PreparationDate = x.PreparationDate,
                    ToPage = x.ToPage,
                    TopicAr = x.TopicAr,
                    TopicEn = x.TopicEn,
                    SchoolBrancheId = x.SchoolBrancheId ?? Guid.Empty,
                    ClassRooms = x.PreparationClassRooms.Select(x => new PreparationClassRoomDto()
                    {
                        Id = x.Id,
                        ClassRoomId = x.ClassRoomId,
                        NameAr = x.ClassRoom.Name,
                        NameEn = x.ClassRoom.NameEn,
                    }).ToList(),
                    Attachments = x.Attachments.Select(at => new PreparationAttachmentDto()
                    {
                        Id = at.Id,
                        FileName = at.FileName,
                        FilePath = at.FilePath,
                    }).ToList(),
                    Createdby = x.CreatedById,

                })
                .ToList();

            var user = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>().GetAllAsNoTracking(x => !x.IsDeleted && list.Select(c => c.Createdby.ToString()).ToList().Contains(x.UserId)).ToList();

            foreach (var item in list)
            {
                item.CreatedName = user.Where(x => x.UserId == item.Createdby.ToString()).Select(x => x.User.FullName).FirstOrDefault();
             }
            var response = new GetAllPreparationsResponse()
            {
                Preparations = list,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize,
                TotalPages = pagination.TotalPages,
                TotalItems = pagination.TotalItems,
            };

            return ResponseResult<GetAllPreparationsResponse>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }
}
