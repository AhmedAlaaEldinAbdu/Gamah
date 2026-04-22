using GradeX.Application.Features.School.Preparation.Dto;
using GradeX.Application.Features.School.Preparation.Query.GetByIdMobile;

namespace GradeX.Application.Features.School.Preparation.Command.UpdateMobile
{
    public class UpdatePreparationMobileHandler(
        IUnitOfWork _unitOfWork, IMediator _mediator, IUploadService _uploadService, IMapper _mapper
        , IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdatePreparationMobileCommand, TeacherResponseResult<Preparation.Dto.GetPreparationByIdMobileDto>>
    {
        public async Task<TeacherResponseResult<GetPreparationByIdMobileDto>> Handle(UpdatePreparationMobileCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.School.Preparation>().GetAllAsTracking(x => !x.IsDeleted && x.Id == request.Id).FirstOrDefault();
            entity = _mapper.Map(request.Request, entity);

            #region remove lists
            var attchments = entity.Attachments.ToList();
            var classRooms = entity.PreparationClassRooms.ToList();
            if (attchments.Any())
                await _unitOfWork.Repository<Domain.Entities.School.PreparationAttachment>().DeleteRangeAsync(attchments);
            if (classRooms.Any())
                await _unitOfWork.Repository<Domain.Entities.School.PreparationClassRoom>().DeleteRangeAsync(classRooms);
            #endregion

            if (request.Request.Attachments != null)
            {

                foreach (var attachment in request.Request.Attachments)
                {
                    var att = new Domain.Entities.School.PreparationAttachment();
                    var path = await _uploadService.UploadFileSmartAsync(
                     attachment, "Preparation/" + Guid.NewGuid() + "Attachments");

                    att.FilePath = path;
                    att.FileName = attachment.FileName;
                    entity.Attachments.Add(att);
                }
            }

            if (request.Request.ClassRoomIds != null)
            {
                foreach (var item in request.Request.ClassRoomIds)
                {
                    entity.PreparationClassRooms.Add(new Domain.Entities.School.PreparationClassRoom()
                    {
                        ClassRoomId = item
                    });
                }
            }
            await _unitOfWork.Repository<Domain.Entities.School.Preparation>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(new GetPreparationByIdMobileQuery(entity.Id));
            return TeacherResponseResult<GetPreparationByIdMobileDto>.Success(result.Data, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}
