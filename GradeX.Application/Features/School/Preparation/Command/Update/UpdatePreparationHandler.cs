

using GradeX.Application.Features.School.Preparation.Dto;
using GradeX.Application.Features.School.Preparation.Query.GetById;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.School.Preparation.Command.Update
{
    public class UpdatePreparationHandler(IUnitOfWork _unitOfWork , IMediator _mediator , IWebHostEnvironment _hosting, IMapper _mapper) 
        : IRequestHandler<UpdatePreparationCommand, ResponseResult<Preparation.Dto.PreparationDto>>
    {
        public async Task<ResponseResult<PreparationDto>> Handle(UpdatePreparationCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.School.Preparation>().GetAllAsTracking(x => !x.IsDeleted && x.Id == request.Id).FirstOrDefault();
            entity  = _mapper.Map(request.Request , entity);

            #region remove lists
            var attchments = entity.Attachments.ToList();
            var classRooms = entity.PreparationClassRooms.ToList();
            if (attchments.Any())
                _unitOfWork.Repository<Domain.Entities.School.PreparationAttachment>().DeleteRangeAsync(attchments);
            if(classRooms.Any())
                _unitOfWork.Repository<Domain.Entities.School.PreparationClassRoom>().DeleteRangeAsync(classRooms);
            #endregion

            if (request.Request.Attachments != null)
            {
                
                foreach (var attachment in request.Request.Attachments)
                {
                    var att = new Domain.Entities.School.PreparationAttachment();
                    var path = await Upload.UploadFileSmartAsync(
                     attachment, _hosting, "Preparation/" + Guid.NewGuid() + "Attachments");

                    if (path == "نوع الملف غير مسموح." || path == "حجم الملف كبير." || path == "الملف فارغ.")
                    {
                        return ResponseResult<PreparationDto>.Error(path);
                    }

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
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            var result = await _mediator.Send(new GetPreparationByIdQuery(entity.Id));
            return ResponseResult<PreparationDto>.Success(result.Data, "UPDATED_SUCCESSFULLY");
        }
    }
}
