namespace GradeX.Application.Features.TermsAndConditions.Query.GetAll
{
    public class GetTermsQuery : IRequest<ResponseResult<string>>
    {
        public string IpAddress { get; set; } = string.Empty;
        public string Lang { get; set; } = "en";
    }
}
