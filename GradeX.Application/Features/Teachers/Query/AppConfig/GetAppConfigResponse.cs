namespace GradeX.Application.Features.Teachers.Query.AppConfig
{
    public class GetAppConfigResponse
    {
        public List<AppConfigCountryDto> Countries { get; set; }
        public List<AppConfigMaterialDto> Materials { get; set; }
    }
    public class AppConfigCountryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class AppConfigMaterialDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

}
