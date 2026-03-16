using GradeX.Application.Features.School.Preparation.Dto;
using GradeX.Application.Features.School.Preparation.Query.GetByIdMobile;

namespace GradeX.Application.Features.School.Preparation.Command.CreateMobile
{
    public class CreatePreparationMoabileHandler(
        IUnitOfWork _unitOfWork, IMapper _mapper, IUploadService _uploadService, IMediator _mediator
        , IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreatePreparationMoabileCommand, TeacherResponseResult<Preparation.Dto.GetPreparationByIdMobileDto>>
    {
        public async Task<TeacherResponseResult<GetPreparationByIdMobileDto>> Handle(CreatePreparationMoabileCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Domain.Entities.School.Preparation>(request.Request);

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
            await _unitOfWork.Repository<Domain.Entities.School.Preparation>().AddAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            var result = await _mediator.Send(new GetPreparationByIdMobileQuery(entity.Id));
            return TeacherResponseResult<GetPreparationByIdMobileDto>.Success(result.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
