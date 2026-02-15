using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.School.Preparation.Command.Create;
using GradeX.Application.Features.School.Preparation.Dto;
using GradeX.Application.Features.School.Preparation.Query.GetById;
using GradeX.Application.Features.School.Preparation.Query.GetByIdMobile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.School.Preparation.Command.CreateMobile
{
    public class CreatePreparationMoabileHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IWebHostEnvironment _hosting, IMediator _mediator)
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
                    var path = await Upload.UploadFileSmartAsync(
                     attachment, _hosting, "Preparation/" + Guid.NewGuid() + "Attachments");

                    if (path == "نوع الملف غير مسموح." || path == "حجم الملف كبير." || path == "الملف فارغ.")
                    {
                        throw new NotFoundException(path);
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
            await _unitOfWork.Repository<Domain.Entities.School.Preparation>().AddAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            var result = await _mediator.Send(new GetPreparationByIdMobileQuery(entity.Id));
            return TeacherResponseResult<GetPreparationByIdMobileDto>.Success(result.Data, "ADDED_SUCCESSFULY");
        }
    }
}
