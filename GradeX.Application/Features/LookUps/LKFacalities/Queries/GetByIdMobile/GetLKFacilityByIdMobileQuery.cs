

using GradeX.Application.Features.LookUps.Dtos;

namespace GradeX.Application.Features.LookUps.LKFacalities.Queries.GetByIdMobile
{
    public class GetLKFacilityByIdMobileQuery : IRequest<ResponseResult<Dtos.GetLKFacilityByIdMobileDto>> 
    {
        public Guid Id { get; set; }
        public string Language { get; set; } = "ar";
    }

    public class GetLKFacilityByIdMobileHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetLKFacilityByIdMobileQuery, ResponseResult<Dtos.GetLKFacilityByIdMobileDto>>
    {
        public async Task<ResponseResult<GetLKFacilityByIdMobileDto>> Handle(GetLKFacilityByIdMobileQuery request, CancellationToken cancellationToken)
        {
            var lang = request.Language?.ToLower() ?? "ar";
            var entity =  _unitOfWork.LKRepository<Domain.Entities.LookUps.LKFacilities>()
                .GetAllAsNoTracking(x=> x.Id ==request.Id)
                .Select(x=> new GetLKFacilityByIdMobileDto()
                {
                    Id = x.Id,
                    Name = lang == "en" ? x.EnglishName : x.ArabicName,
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
