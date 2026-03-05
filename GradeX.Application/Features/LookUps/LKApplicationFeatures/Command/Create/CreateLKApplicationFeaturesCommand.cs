using Ardalis.Result;
using GradeX.Application.Features.LookUps.LKApplicationFeatures.Dtos;

namespace GradeX.Application.Features.LookUps.LKApplicationFeatures.Command.Create
{
    public class CreateLKApplicationFeaturesCommand : IRequest<Ardalis.Result.Result<LKApplicationFeaturesDto>>
    {
        public CreateLKApplicationFeatuersDto Dto { get; set; }
    }
    public class CreateLKApplicationFeaturesCommandHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateLKApplicationFeaturesCommand, Ardalis.Result.Result<LKApplicationFeaturesDto>>
    {
        public async Task<Result<LKApplicationFeaturesDto>> Handle(CreateLKApplicationFeaturesCommand request, CancellationToken cancellationToken)
        {
            var entity = new Domain.Entities.LookUps.LKApplicationFeatures
            {
                ArabicName = request.Dto.ArabicName,
                EnglishName = request.Dto.EnglishName,
                IsSeed = false
            };


            await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKApplicationFeatures>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var response = new LKApplicationFeaturesDto
            {
                Id = entity.Id,
                NameAr = entity.ArabicName,
                NameEn = entity.EnglishName
            };

            return Ardalis.Result.Result.Success(response, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
