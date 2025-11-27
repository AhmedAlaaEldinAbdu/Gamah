

using Ardalis.Result;
using GradeX.Application.Common.Response;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;
using GradeX.Application.Features.School.JobAdvertisment.Dto;
using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.School;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Command.Create
{
    public class CreateApplicationsJobAdvertisementHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator , IWebHostEnvironment _hosting) 
        : IRequestHandler<CreateApplicationsJobAdvertisementCommand, ResponseResult<ApplicationsJobAdvertisementDto>>
    {
        public async Task<ResponseResult<ApplicationsJobAdvertisementDto>> Handle(CreateApplicationsJobAdvertisementCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Domain.Entities.School.ApplicationsJobAdvertisement>(request.dto);


            if (request.dto.ResumeFile != null)
            {

                var path = await Upload.UploadFileSmartAsync(
                 request.dto.ResumeFile, _hosting, "ApplicationsJobAdvertisement/" + Guid.NewGuid() + "Attachments");

                if (path == "نوع الملف غير مسموح." || path == "حجم الملف كبير." || path == "الملف فارغ.")
                {
                    return ResponseResult<ApplicationsJobAdvertisementDto>.Error(path);
                }
                entity.ResumeFile = path;

            }
            await _unitOfWork.Repository<Domain.Entities.School.ApplicationsJobAdvertisement>().AddAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<ApplicationsJobAdvertisementDto>.Success( new ApplicationsJobAdvertisementDto{Id = entity.Id});
        }
    }
}
