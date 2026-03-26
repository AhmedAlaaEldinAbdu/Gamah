

using GradeX.Application.Features.LookUps.Dtos;

namespace GradeX.Application.Features.LookUps.LKFacalities.Queries.GetByIdMobile
{
    public class GetLKFacilityByIdMobileQuery : IRequest<ResponseResult<Dtos.GetLKFacilityByIdMobileDto>> 
    {
        public Guid Id { get; set; }
    }

    public class GetLKFacilityByIdMobileHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentLanguage _currentLanguage)
        : IRequestHandler<GetLKFacilityByIdMobileQuery, ResponseResult<Dtos.GetLKFacilityByIdMobileDto>>
    {
        public async Task<ResponseResult<GetLKFacilityByIdMobileDto>> Handle(GetLKFacilityByIdMobileQuery request, CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;
            var entity =  _unitOfWork.LKRepository<Domain.Entities.LookUps.LKFacilities>()
                .GetAllAsNoTracking(x=> x.Id ==request.Id)
                .Select(x=> new GetLKFacilityByIdMobileDto()
                {
                    Id = x.Id,
                    Name = lang.Localize(x.ArabicName ?? "", x.EnglishName ?? ""),
                    Description = x.Description ?? "",
                    ImageUrl = x.ImageUrl ?? ""
                }).FirstOrDefault();
                ;
            if (entity == null)
                return ResponseResult<GetLKFacilityByIdMobileDto>.Error(_localizer["NOT_FOUND"]);


            return ResponseResult<GetLKFacilityByIdMobileDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
