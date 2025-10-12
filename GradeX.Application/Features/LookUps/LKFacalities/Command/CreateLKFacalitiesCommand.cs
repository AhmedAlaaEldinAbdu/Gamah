using Ardalis.Result;
using GradeX.Application.Features.LookUps.Dtos;
using GradeX.Application.Helpers.UploadHelper;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.LookUps.LKFacilities.Command
{
    public class CreateLKFacilitiesCommand : IRequest<Result<Guid>>
    {
        public CreateLKFacilitiesDto Dto { get; set; }
    }

    public class CreateLKFacilitiesCommandHandler(IUnitOfWork _unitOfWork, IWebHostEnvironment _hosting) : IRequestHandler<CreateLKFacilitiesCommand, Result<Guid>>
    {

        public async Task<Result<Guid>> Handle(CreateLKFacilitiesCommand request, CancellationToken cancellationToken)
        {
            string? imagePath = null;
            if (request.Dto.ImageUrl != null)
            {
                imagePath = await Upload.UploadImage(
                    request.Dto.ImageUrl,
                    _hosting,
                    "Facilities/Images"
                );
            }

            var entity = new Domain.Entities.LookUps.LKFacilities
            {
                ArabicName = request.Dto.ArabicName,
                EnglishName = request.Dto.EnglishName,
                Description = request.Dto.Description,
                ImageUrl = imagePath,
                IsSeed = false
            };

            await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKFacilities>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result.Success(entity.Id, "ADDED_SUCCESSFULLY");
        }
    }
}
