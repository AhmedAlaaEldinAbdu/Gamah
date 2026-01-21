namespace GradeX.Application.Features.Teachers.Query.AppConfig
{
    public class GetAppConfigResponse
    {
        public List<AppConfigCountryDto> Countries { get; set; }
        public List<AppConfigMaterialDto> Materials { get; set; }
        public List<AppConfigQualificationDto> Qualifications { get; set; }
        public List<AppConfigTeacherLevelDto> TeacherLevels { get; set; }
        public List<AppConfigSchoolStageDto> SchoolStages { get; set; }
        public List<AppConfigAcademicSubSystemDto> AcademicSubSystems { get; set; }
        public List<AppConfigLanguageLevelDto> LanguageLevels { get; set; }
        public List<AppConfigLanguageDto> Languages { get; set; }
    }
    public class AppConfigRegionDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<AppConfigCityDto> Cities { get; set; } = new List<AppConfigCityDto>();
    }
    public class AppConfigCityDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class AppConfigCountryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string CountryCode { get; set; }
        public string AreaCode { get; set; }
        public string flag { get; set; }
        public List<AppConfigRegionDto> Regions { get; set; } = new List<AppConfigRegionDto>();
    }
    public class AppConfigMaterialDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class AppConfigQualificationDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class AppConfigTeacherLevelDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class AppConfigSchoolStageDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class AppConfigAcademicSubSystemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class AppConfigLanguageLevelDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class AppConfigLanguageDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
