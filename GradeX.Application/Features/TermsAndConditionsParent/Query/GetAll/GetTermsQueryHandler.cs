using GradeX.Application.Features.TermsAndConditions.TermsProviderHelper;
using GradeX.Infrastructure.Interfaces;

namespace GradeX.Application.Features.TermsAndConditions.Query.GetAll
{
    public class GetTermsQueryHandler(IClientLocationService _locationService, ITermsProvider _termsProvider)
    : IRequestHandler<GetTermsQuery, ResponseResult<string>>
    {
        public async Task<ResponseResult<string>> Handle(
            GetTermsQuery request,
            CancellationToken cancellationToken)
        {
            var countryCode =
                _locationService.GetCountryCode(request.IpAddress);

            var html = _termsProvider.GetTermsHtml(countryCode, request.Lang);

            return ResponseResult<string>.Success(html, "RETRIEVED_SUCCESSFULLY");
        }
    }

}
