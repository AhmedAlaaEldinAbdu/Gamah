using GradeX.Application.Features.TermsAndConditions.TermsProviderHelper;

namespace GradeX.Application.Features.TermsAndConditions.Query.GetAll
{
    public class GetTermsQueryHandler(IClientLocationService _locationService, 
        ITermsProvider _termsProvider, IStringLocalizer<SharedResource> _localizer)
    : IRequestHandler<GetTermsQuery, ResponseResult<string>>
    {
        public async Task<ResponseResult<string>> Handle(
            GetTermsQuery request,
            CancellationToken cancellationToken)
        {
            var countryCode =
                _locationService.GetCountryCode(request.IpAddress);

            var html = _termsProvider.GetTermsHtml(countryCode, request.Lang);

            return ResponseResult<string>.Success(html, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}
