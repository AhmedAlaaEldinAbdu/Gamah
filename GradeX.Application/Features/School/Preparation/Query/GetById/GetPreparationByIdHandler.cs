using GradeX.Application.Features.School.Preparation.Dto;
using System.Collections.Generic;

namespace GradeX.Application.Features.School.Preparation.Query.GetById
{
    public class GetPreparationByIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetPreparationByIdQuery, ResponseResult<Preparation.Dto.PreparationDto>>
    {
        public async Task<ResponseResult<PreparationDto>> Handle(GetPreparationByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.School.Preparation>()
                .GetAllAsNoTracking(x => x.Id == request.Id)
                .Select(x => new PreparationDto()
                {
                    Id = x.Id,
                    BookId = x.BookId,
                    PreparationNumber = x.PreparationNumber,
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
                    ClassRooms = x.PreparationClassRooms.Select(x=> new PreparationClassRoomDto()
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
                        FilePath   = at.FilePath,
                    }).ToList(),
                    Createdby = x.CreatedById,

                })
                .FirstOrDefault();

            

            return ResponseResult<PreparationDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
        }
    }
}
