

using GradeX.Application.Features.School.Preparation.Dto;
using GradeX.Application.Features.School.Preparation.Query.GetById;
using GradeX.Application.Helpers;
using GradeX.Infrastructure.Interfaces;

namespace GradeX.Application.Features.School.Preparation.Query.GetByIdMobile
{
    public class GetPreparationByIdMobileHandler(IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage) :
        IRequestHandler<GetPreparationByIdMobileQuery, TeacherResponseResult<Preparation.Dto.GetPreparationByIdMobileDto>>
    {
        public async Task<TeacherResponseResult<GetPreparationByIdMobileDto>> Handle(GetPreparationByIdMobileQuery request, CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;
            var entity = _unitOfWork.Repository<Domain.Entities.School.Preparation>()
                .GetAllAsNoTracking(x => x.Id == request.Id)
                .Select(x => new GetPreparationByIdMobileDto()
                {
                    Id = x.Id,
                    BookId = x.BookId,
                    PreparationNumber = x.PreparationNumber,
                    BookName = x.Book.Name,
                    GradeId = x.GradeId,
                    GradeName= lang.Localize(
                            x.Grade.NameAr,
                            x.Grade.NameEn),
                    Content = lang.Localize(
                            x.ContentAr,
                           x.ContentEn),
                    FromPage = x.FromPage,
                    MaterialId = x.MaterialId,
                    MaterialName = lang.Localize(
                            x.Material.Name,
                            x.Material.NameEn),
                    PreparationDate = x.PreparationDate,
                    ToPage = x.ToPage,
                    Topic= lang.Localize(
                            x.TopicAr,
                            x.TopicEn),
                    SchoolBrancheId = x.SchoolBrancheId ?? Guid.Empty,
                    ClassRooms = x.PreparationClassRooms.Select(x => new PreparationClassRoomMobileDto()
                    {
                        Id = x.Id,
                        ClassRoomId = x.ClassRoomId,
                        Name = lang.Localize(
                            x.ClassRoom.Name,
                            x.ClassRoom.NameEn),
                    }).ToList(),
                    Attachments = x.Attachments.Select(at => new PreparationAttachmentDto()
                    {
                        Id = at.Id,
                        FileName = at.FileName,
                        FilePath = at.FilePath,
                    }).ToList(),
                    Createdby = x.CreatedById,

                })
                .FirstOrDefault();



            return TeacherResponseResult<GetPreparationByIdMobileDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
        }
    }
}
