namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void SystemSettingMapping()
        {
            CreateMap<CreateSystemSettingDto, SystemSetting>().ReverseMap();

        }
    }
}
